using UnityEngine;

namespace FugaDelMisti.NivelesFinales
{
    public sealed class VisualPersonajeFinal : MonoBehaviour
    {
        public ControladorNivelFinal juego;
        public EnemigoFinal enemigo;
        public Animation animacion;
        public bool esGuardia;
        public float giroDerecha = -90f;
        public GameObject efectoPropulsor;

        private Vector3 anterior;
        private Vector3 escalaBase;
        private Vector3 posicionBase;
        private bool enAire;
        private float aterrizaje;
        private PerfilMovimiento perfil;
        private int sentido = 1;
        private string actual;
        private CharacterController controlador;

        private void Start()
        {
            if (!esGuardia && !juego)
                juego = GetComponentInParent<ControladorNivelFinal>();
            anterior = transform.parent ? transform.parent.position : transform.position;
            escalaBase = transform.localScale;
            posicionBase = transform.localPosition;
            if (!esGuardia && juego)
                controlador = juego.GetComponent<CharacterController>();

            if (animacion)
            {
                animacion.playAutomatically = false;
                perfil = Resources.Load<PerfilMovimiento>(esGuardia ? "MovimientoGuardia" : "MovimientoMensajero");
                if (perfil) perfil.Aplicar(animacion);
            }
        }

        private void LateUpdate()
        {
            bool detenida = juego != null && juego.SimulacionDetenida;
            Transform raiz = transform.parent ? transform.parent.transform : transform;
            Vector3 posicion = raiz.position;
            float avance = posicion.x - anterior.x;
            anterior = posicion;
            float dt = Mathf.Max(Time.deltaTime, 0.0001f);
            float velocidad = Mathf.Abs(avance) / dt;
            float pasoBase = esGuardia ? 1.67f : 4.41f;

            if (animacion)
            {
                foreach (AnimationState estado in animacion)
                {
                    float ritmo = estado.name == "Carrera" ? Mathf.Clamp(velocidad / pasoBase, 0.35f, 1.65f) : 1f;
                    estado.speed = detenida ? 0f : ritmo;
                }
            }

            if (detenida)
                return;

            if (velocidad > 0.065f)
                sentido = avance > 0f ? 1 : -1;
            else if (!esGuardia && juego != null)
                sentido = juego.SentidoJugador;
            else if (esGuardia && enemigo != null)
                sentido = enemigo.Sentido;

            float inclinacionDeslize = (!esGuardia && juego != null && juego.Deslizando) ? -38f : 0f;
            float inclinacionAtaque = (!esGuardia && juego != null && juego.Atacando) ? 20f : 0f;

            var destino = Quaternion.Euler(0f, giroDerecha + (sentido < 0 ? 180f : 0f), inclinacionDeslize + inclinacionAtaque);
            transform.localRotation = Quaternion.RotateTowards(transform.localRotation, destino, 1100f * Time.deltaTime);

            if (!esGuardia && juego != null)
            {
                bool deslizando = juego.Deslizando;
                Vector3 targetScale = deslizando
                    ? new Vector3(escalaBase.x, escalaBase.y * 0.58f, escalaBase.z)
                    : escalaBase;
                transform.localScale = Vector3.Lerp(transform.localScale, targetScale, 18f * Time.deltaTime);
                transform.localPosition = deslizando
                    ? posicionBase + new Vector3(0f, -0.05f, 0f)
                    : posicionBase;

                if (efectoPropulsor)
                    efectoPropulsor.SetActive(juego.ImpulsoActivo);

                // Subtle blink during post-hit immunity
                if (juego.InmuneActivo)
                {
                    bool visible = Mathf.Repeat(Time.time * 16f, 1f) > 0.35f;
                    foreach (var r in GetComponentsInChildren<Renderer>(true))
                        r.enabled = visible;
                }
                else
                {
                    foreach (var r in GetComponentsInChildren<Renderer>(true))
                        r.enabled = true;
                }
            }

            if (!animacion)
                return;

            bool aire = !esGuardia && controlador && !controlador.isGrounded;
            if (enAire && !aire)
                aterrizaje = perfil ? perfil.duracionAterrizaje : 0.16f;
            enAire = aire;
            aterrizaje -= Time.deltaTime;

            string clip = velocidad > 0.065f ? "Carrera" : "Reposo";
            if (aire)
                clip = (juego && juego.ImpulsoActivo) ? "Impulso" : (juego && juego.VelocidadVertical > 0f) ? "Salto" : "Caida";
            else if (aterrizaje > 0f)
                clip = "Aterrizaje";

            if (actual == clip)
                return;
            actual = clip;
            if (animacion.GetClip(clip) != null)
                animacion.CrossFade(clip, perfil ? perfil.mezcla : 0.09f);
        }
    }
}
