using UnityEngine;

namespace FugaDelMisti
{
    [ExecuteAlways,DefaultExecutionOrder(500)]
    public sealed class PanoramaMisti : MonoBehaviour
    {
        public Camera camara;
        public float inicioX = 6f, finX = 29f;
        [Range(1f,2f)] public float ampliacion = 1.22f;
        [Range(-.3f,.3f)] public float altura = -.08f;

        void LateUpdate() => Ajustar();

        public void Ajustar()
        {
            if (!camara || !camara.orthographic) return;
            float alto = 2f * camara.orthographicSize;
            float ancho = alto * camara.aspect;
            float h = Mathf.Max(alto,ancho * 768f/1376f) * ampliacion;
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
