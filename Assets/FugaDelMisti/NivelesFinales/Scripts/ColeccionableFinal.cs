using UnityEngine;

namespace FugaDelMisti.NivelesFinales
{
    public enum TipoColeccionable
    {
        Evidencia,
        Bateria,
        Extraccion,
        Checkpoint
    }

    public sealed class ColeccionableFinal : MonoBehaviour
    {
        public TipoColeccionable tipo;
        public string pruebaId;
        public Collider colisionador;
        public GameObject visual;
        public Renderer indicadorRenderer;
        public Light luzIndicadora;
        public bool flotar = true;

        [HideInInspector] public bool recogido;
        [HideInInspector] public bool bloqueadoPorJefe;
        private Vector3 baseLocalPos;
        private float fase;

        private void Awake()
        {
            if (!colisionador) colisionador = GetComponent<Collider>();
            if (visual) baseLocalPos = visual.transform.localPosition;
            fase = (transform.position.x + transform.position.y) * 0.45f;
        }

        public void ActualizarVisual(float elapsed, bool requisitosListos)
        {
            if (tipo == TipoColeccionable.Evidencia || tipo == TipoColeccionable.Bateria)
            {
                if (recogido || !visual) return;
                if (flotar)
                {
                    float offset = Mathf.Sin(elapsed * 2.6f + fase) * 0.10f;
                    visual.transform.localPosition = baseLocalPos + Vector3.up * offset;
                    visual.transform.Rotate(0f, 52f * Time.deltaTime, 0f, Space.Self);
                }
            }
            else if (tipo == TipoColeccionable.Extraccion)
            {
                Color c = bloqueadoPorJefe
                    ? new Color(0.95f, 0.25f, 0.20f)
                    : requisitosListos
                        ? new Color(0.15f, 0.90f, 0.50f)
                        : new Color(0.95f, 0.72f, 0.15f);

                if (indicadorRenderer)
                {
                    var mat = indicadorRenderer.material;
                    if (mat.HasProperty("_Color")) mat.color = c;
                    if (mat.HasProperty("_BaseColor")) mat.SetColor("_BaseColor", c);
                }
                if (luzIndicadora)
                {
                    luzIndicadora.color = c;
                    luzIndicadora.intensity = requisitosListos ? 2.4f + 0.5f * Mathf.Sin(elapsed * 5f) : 1.4f;
                }
            }
        }

        public void MarcarRecogido(bool estado)
        {
            recogido = estado;
            gameObject.SetActive(!estado);
        }

        public void ActivarCheckpoint()
        {
            if (recogido) return;
            recogido = true;
            if (indicadorRenderer)
            {
                var c = new Color(0.20f, 0.92f, 0.55f);
                if (indicadorRenderer.material.HasProperty("_Color")) indicadorRenderer.material.color = c;
                if (indicadorRenderer.material.HasProperty("_BaseColor")) indicadorRenderer.material.SetColor("_BaseColor", c);
            }
            if (luzIndicadora) luzIndicadora.color = new Color(0.20f, 0.92f, 0.55f);
        }

        public void ReiniciarCheckpoint()
        {
            recogido = false;
            if (indicadorRenderer)
            {
                var c = new Color(0.25f, 0.65f, 0.95f);
                if (indicadorRenderer.material.HasProperty("_Color")) indicadorRenderer.material.color = c;
                if (indicadorRenderer.material.HasProperty("_BaseColor")) indicadorRenderer.material.SetColor("_BaseColor", c);
            }
            if (luzIndicadora) luzIndicadora.color = new Color(0.25f, 0.65f, 0.95f);
        }
    }
}
