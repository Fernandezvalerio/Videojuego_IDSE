using UnityEngine;
using UnityEngine.Rendering;

namespace FugaDelMisti
{
    [ExecuteAlways,DefaultExecutionOrder(500)]
    public sealed class PanoramaMisti : MonoBehaviour
    {
        public Camera camara;
        public float inicioX = 6f, finX = 29f;
        [Range(1f,2f)] public float ampliacion = 1.22f;
        [Range(-.3f,.3f)] public float altura = -.08f;

        private void OnEnable() => RenderPipelineManager.beginCameraRendering += AjustarAntesDeRenderizar;
        private void OnDisable() => RenderPipelineManager.beginCameraRendering -= AjustarAntesDeRenderizar;
        private void LateUpdate() => Ajustar();

        private void AjustarAntesDeRenderizar(ScriptableRenderContext _, Camera actual)
        {
            if (actual == camara) Ajustar();
        }

        public void Ajustar()
        {
            if (!camara || !camara.orthographic) return;
            float alto = 2f * camara.orthographicSize;
            float ancho = alto * camara.aspect;
            float h = Mathf.Max(alto,ancho * 768f/1376f) * ampliacion * 1.06f;
            float w = h * 1376f/768f;
            float fase = Mathf.InverseLerp(inicioX,finX,camara.transform.position.x);
            var c = camara.transform;
            float margen = (w-ancho)*.5f;
            transform.SetPositionAndRotation(c.position+c.forward*55f+c.right*((1f-2f*fase)*margen*.82f)
                +c.up*Mathf.Clamp(alto*altura,-(h-alto)*.5f,(h-alto)*.5f),c.rotation);
            transform.localScale = new Vector3(w,h,1f);
        }
    }
}
