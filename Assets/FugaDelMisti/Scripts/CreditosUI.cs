using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

public class CreditosUI : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI texto;
    [SerializeField] private float velocidad = 70f;
    [SerializeField] private float pausaFinal = 2f;
    [SerializeField] private string escenaMenu = "MenuPrincipal";

    private RectTransform rt;
    private float yFinal;
    private bool terminado;
    private float tiempoFin;

    private void Start()
    {
        if (texto == null)
        {
            enabled = false;
            return;
        }

        rt = texto.rectTransform;
        LayoutRebuilder.ForceRebuildLayoutImmediate(rt);
        float alto = rt.rect.height;
        var padre = (RectTransform)rt.parent;

        // Empieza justo debajo de la pantalla y sube hasta salir por arriba
        rt.anchoredPosition = new Vector2(0f, -padre.rect.height);
        yFinal = alto;
    }

    private void Update()
    {
#if ENABLE_INPUT_SYSTEM
        if (Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            Volver();
            return;
        }
#endif
        if (!terminado)
        {
            Vector2 pos = rt.anchoredPosition;
            pos.y += velocidad * Time.deltaTime;
            if (pos.y >= yFinal)
            {
                pos.y = yFinal;
                terminado = true;
                tiempoFin = Time.time;
            }
            rt.anchoredPosition = pos;
        }
        else if (Time.time - tiempoFin > pausaFinal)
        {
            Volver();
        }
    }

    public void Volver()
    {
        if (Application.CanStreamedLevelBeLoaded(escenaMenu))
            SceneManager.LoadScene(escenaMenu);
        else
            Debug.LogWarning("La escena '" + escenaMenu + "' no está en Build Settings.");
    }
}