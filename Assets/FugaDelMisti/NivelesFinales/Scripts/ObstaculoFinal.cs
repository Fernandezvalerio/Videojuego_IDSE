using UnityEngine;

namespace FugaDelMisti.NivelesFinales
{
    public enum TipoObstaculo
    {
        CompuertaMovil,
        TuberiaVapor,
        MaquinariaPesada,
        ZonaViento,
        ObstaculoBajo,
        ObjetoEmpujable,
        PerseguidorHuida
    }

    public sealed class ObstaculoFinal : MonoBehaviour
    {
        public TipoObstaculo tipo;

        [Header("Compuerta / Vapor / Maquinaria")]
        public Transform parteMovil;
        public Renderer avisoRenderer;
        public Collider zonaDanio;
        public float ciclo = 5.2f;
        public float desfase;
        public float alturaRecorrido = 3.0f;

        [Header("Viento Fuerte")]
        public float empujeVientoX = -3.1f;
        public Transform[] particulasViento;
        public Collider[] coberturasViento;

        [Header("Objeto Empujable")]
        public Collider colisionadorCaja;
        public float limiteMinX = -100f;
        public float limiteMaxX = 200f;
        private Vector3 origen;

        [Header("Persecución Nivel 12")]
        public float xActivacion = 3f;
        public float xDesactivacion = 57f;
        public float velocidadPersecucion = 3.65f;
        public bool persecucionActiva { get; private set; }
        public bool persecucionTerminada { get; private set; }

        private void Awake()
        {
            origen = transform.position;
            if (!colisionadorCaja) colisionadorCaja = GetComponent<Collider>();
        }

        public void ReiniciarObstaculo()
        {
            transform.position = origen;
            persecucionActiva = false;
            persecucionTerminada = false;
            if (tipo == TipoObstaculo.CompuertaMovil && parteMovil)
                parteMovil.localPosition = Vector3.zero;
            if (tipo == TipoObstaculo.MaquinariaPesada && parteMovil)
                parteMovil.localPosition = Vector3.up * alturaRecorrido;
            if (tipo == TipoObstaculo.TuberiaVapor && parteMovil)
                parteMovil.gameObject.SetActive(false);
        }

        public void ActualizarObstaculo(float dt, float elapsed, Transform jugador)
        {
            switch (tipo)
            {
                case TipoObstaculo.CompuertaMovil:
                    if (!parteMovil) return;
                    float c = Mathf.Repeat(elapsed + desfase, ciclo);
                    float apertura = Mathf.Clamp01(Mathf.Min(c - 0.8f, (ciclo - 0.7f) - c)) * alturaRecorrido;
                    parteMovil.localPosition = Vector3.up * apertura;
                    break;

                case TipoObstaculo.TuberiaVapor:
                    if (!parteMovil) return;
                    float fase = Mathf.Repeat(elapsed + desfase, ciclo);
                    bool activo = fase >= ciclo * 0.54f;
                    parteMovil.gameObject.SetActive(activo);
                    if (avisoRenderer)
                        avisoRenderer.enabled = fase >= ciclo * 0.34f && (activo || Mathf.Repeat(fase, 0.24f) < 0.14f);
                    if (activo)
                        parteMovil.localScale = new Vector3(1f, 0.92f + 0.08f * Mathf.Sin(elapsed * 14f), 1f);
                    break;

                case TipoObstaculo.MaquinariaPesada:
                    if (!parteMovil) return;
                    float fm = Mathf.Repeat(elapsed + desfase, ciclo);
                    float ratioAviso = ciclo * 0.35f;
                    float ratioGolpe = ciclo * 0.55f;
                    float ratioSube = ciclo * 0.72f;
                    float y;
                    bool peligro = false;
                    if (fm < ratioAviso)
                    {
                        y = alturaRecorrido;
                    }
                    else if (fm < ratioGolpe)
                    {
                        // Vibración de aviso arriba antes de caer
                        y = alturaRecorrido - 0.12f * Mathf.Sin(elapsed * 32f);
                    }
                    else if (fm < ratioSube)
                    {
                        float t = Mathf.Clamp01((fm - ratioGolpe) / 0.18f);
                        y = Mathf.Lerp(alturaRecorrido, 0f, t);
                        peligro = t > 0.35f;
                    }
                    else
                    {
                        float t = Mathf.Clamp01((fm - ratioSube) / (ciclo - ratioSube));
                        y = Mathf.Lerp(0f, alturaRecorrido, t);
                    }
                    parteMovil.localPosition = Vector3.up * y;
                    if (zonaDanio) zonaDanio.enabled = peligro;
                    if (avisoRenderer)
                        avisoRenderer.enabled = fm >= ratioAviso && (fm < ratioSube) && (peligro || Mathf.Repeat(fm, 0.20f) < 0.12f);
                    break;

                case TipoObstaculo.ZonaViento:
                    if (particulasViento != null)
                    {
                        for (int i = 0; i < particulasViento.Length; i++)
                        {
                            var p = particulasViento[i];
                            if (!p) continue;
                            Vector3 lp = p.localPosition;
                            lp.x += empujeVientoX * 2.1f * dt;
                            if (lp.x < -3.5f) lp.x = 3.5f;
                            if (lp.x > 3.5f) lp.x = -3.5f;
                            p.localPosition = lp;
                        }
                    }
                    break;

                case TipoObstaculo.PerseguidorHuida:
                    if (!jugador || persecucionTerminada) return;
                    if (!persecucionActiva && jugador.position.x >= xActivacion)
                        persecucionActiva = true;
                    if (persecucionActiva)
                    {
                        if (jugador.position.x >= xDesactivacion)
                        {
                            persecucionActiva = false;
                            persecucionTerminada = true;
                            return;
                        }
                        float maxX = xDesactivacion - 2.2f;
                        float nuevoX = Mathf.Min(maxX, transform.position.x + velocidadPersecucion * dt);
                        transform.position = new Vector3(nuevoX, transform.position.y, transform.position.z);
                        if (parteMovil)
                            parteMovil.Rotate(0f, 180f * dt, 0f, Space.Self);
                    }
                    break;
            }
        }

        public bool CausaDanio(Bounds playerBounds)
        {
            if (!gameObject.activeInHierarchy) return false;

            switch (tipo)
            {
                case TipoObstaculo.TuberiaVapor:
                    return parteMovil && parteMovil.gameObject.activeSelf && zonaDanio && zonaDanio.bounds.Intersects(playerBounds);

                case TipoObstaculo.MaquinariaPesada:
                    return zonaDanio && zonaDanio.enabled && zonaDanio.bounds.Intersects(playerBounds);

                case TipoObstaculo.PerseguidorHuida:
                    return persecucionActiva && !persecucionTerminada && zonaDanio && zonaDanio.bounds.Intersects(playerBounds);

                default:
                    return false;
            }
        }

        public bool AfectaViento(Bounds playerBounds, out float empuje)
        {
            empuje = 0f;
            if (tipo != TipoObstaculo.ZonaViento || !zonaDanio || !zonaDanio.bounds.Intersects(playerBounds))
                return false;

            if (coberturasViento != null)
            {
                foreach (var cob in coberturasViento)
                {
                    if (cob && cob.bounds.Intersects(playerBounds))
                        return false;
                }
            }

            empuje = empujeVientoX;
            return true;
        }

        public bool IntentarEmpujar(float dirX, float dt, float velocidad)
        {
            if (tipo != TipoObstaculo.ObjetoEmpujable || !colisionadorCaja || Mathf.Abs(dirX) < 0.1f)
                return false;

            float desplazamiento = Mathf.Sign(dirX) * velocidad * dt;
            float destinoX = Mathf.Clamp(transform.position.x + desplazamiento, limiteMinX, limiteMaxX);
            float delta = destinoX - transform.position.x;
            if (Mathf.Abs(delta) < 0.0001f)
                return false;

            Bounds b = colisionadorCaja.bounds;
            Vector3 halfExtents = new Vector3(b.extents.x * 0.92f, b.extents.y * 0.85f, b.extents.z * 0.85f);
            bool bloqueado = Physics.BoxCast(b.center, halfExtents, new Vector3(Mathf.Sign(delta), 0f, 0f),
                out RaycastHit hit, Quaternion.identity, Mathf.Abs(delta) + 0.04f, Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore);

            if (bloqueado && hit.collider != colisionadorCaja && !hit.collider.GetComponent<CharacterController>())
                return false;

            transform.position = new Vector3(destinoX, transform.position.y, transform.position.z);
            return true;
        }
    }
}
