using UnityEngine;
using UnityEngine.EventSystems;

public class EfectoBoton : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    [SerializeField] private float escalaHover = 1.08f;
    [SerializeField] private float velocidad = 12f;

    private Vector3 escalaBase = Vector3.one;
    private Vector3 objetivo = Vector3.one;

    private void Awake()
    {
        escalaBase = transform.localScale;
        objetivo = escalaBase;
    }

    public void OnPointerEnter(PointerEventData datos)
    {
        objetivo = escalaBase * escalaHover;
    }

    public void OnPointerExit(PointerEventData datos)
    {
        objetivo = escalaBase;
    }

    private void OnDisable()
    {
        transform.localScale = escalaBase;
    }

    private void Update()
    {
        transform.localScale = Vector3.Lerp(transform.localScale, objetivo, Time.unscaledDeltaTime * velocidad);
    }
}