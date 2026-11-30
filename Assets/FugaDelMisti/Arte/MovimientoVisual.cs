using UnityEngine;

namespace FugaDelMisti
{
    public sealed class MovimientoVisual : MonoBehaviour
    {
        public AzoteasPrototype juego;
        public Animation animacion;
        public bool guardia;
        public float giroDerecha = -90f;
        private Vector3 anterior;
        private bool enAire;
        private float aterrizaje;
        private PerfilMovimiento perfil;
        private int sentido = 1;
        private string actual;
        private CharacterController controlador;

        void Start()
        {
            anterior = transform.parent.position;
            controlador = juego.GetComponent<CharacterController>();
            animacion.playAutomatically = false;
            perfil = Resources.Load<PerfilMovimiento>(guardia ? "MovimientoGuardia" : "MovimientoMensajero");
            if (perfil) perfil.Aplicar(animacion);
        }

        void LateUpdate()
        {
            Vector3 posicion = transform.parent.position;
            float avance = posicion.x - anterior.x;
            anterior = posicion;
            float velocidad = Mathf.Abs(avance) / Mathf.Max(Time.deltaTime, .0001f);
            float pasoBase = guardia ? 1.67f : 4.41f;
            foreach (AnimationState estado in animacion)
            {
                float ritmo = estado.name == "Carrera" ? Mathf.Clamp(velocidad / pasoBase, .35f, 1.65f) : 1f;
                estado.speed = juego.SimulacionDetenida ? 0f : ritmo;
            }
            if (juego.SimulacionDetenida)
                return;
            if (velocidad > .065f)
                sentido = avance > 0f ? 1 : -1;
            var destino = Quaternion.Euler(0f, giroDerecha + (sentido < 0 ? 180f : 0f), 0f);
            transform.localRotation = Quaternion.RotateTowards(transform.localRotation, destino, 1000f * Time.deltaTime);
            bool aire = !guardia && !controlador.isGrounded;
            if (enAire && !aire)
                aterrizaje = perfil ? perfil.duracionAterrizaje : .16f;
            enAire = aire;
            aterrizaje -= Time.deltaTime;
            string clip = velocidad > .065f ? "Carrera" : "Reposo";
            if (aire)
                clip = juego.ImpulsoActivo ? "Impulso" : juego.VelocidadVertical > 0f ? "Salto" : "Caida";
            else if (aterrizaje > 0f)
                clip = "Aterrizaje";
            if (actual == clip)
                return;
            actual = clip;
            animacion.CrossFade(clip, perfil ? perfil.mezcla : .09f);
        }
    }
}
