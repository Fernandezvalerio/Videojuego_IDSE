using FugaDelMisti;
using FugaDelMisti.NivelesFinales;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif
using UnityEngine;

public class MenuPrincipal : MonoBehaviour
{
    [SerializeField] private Canvas menuOriginal;
    [SerializeField] private Texture2D paisaje;
    [SerializeField] private Texture2D mapaIlustrado;

    private static readonly Color TintaMadera = new(0.17f, 0.095f, 0.067f);
    private static readonly Color Marfil = new(1f, .94f, .77f);
    private static readonly Color Oro = new(1f, .72f, .30f);
    private static readonly Vector2[] Paradas =
    {
        new(.134f,.890f), new(.359f,.889f), new(.593f,.899f), new(.825f,.890f),
        new(.842f,.583f), new(.610f,.586f), new(.372f,.580f), new(.161f,.582f),
        new(.156f,.300f), new(.378f,.301f), new(.622f,.297f), new(.845f,.297f)
    };

    private bool seleccionando;
    private bool expedienteAbierto;
    private readonly InterfazCampana interfaz = new InterfazCampana();
    private bool errorCarga;
    private int seleccionado;
    private GUIStyle titulo, subtitulo, texto, boton, numero;
    private Texture2D disco;
    private float escalaAnterior;

    private void Awake()
    {
        if (menuOriginal) menuOriginal.gameObject.SetActive(false);
        const int tamano = 64;
        disco = new Texture2D(tamano, tamano, TextureFormat.RGBA32, false)
        {
            name = "Forma circular de marcadores",
            wrapMode = TextureWrapMode.Clamp
        };
        var pixeles = new Color32[tamano * tamano];
        for (int y = 0; y < tamano; y++)
        for (int x = 0; x < tamano; x++)
        {
            float radio = new Vector2(x + .5f - tamano * .5f, y + .5f - tamano * .5f).magnitude;
            pixeles[y * tamano + x] = new Color32(255, 255, 255, (byte)(Mathf.Clamp01(tamano * .5f - radio) * 255));
        }
        disco.SetPixels32(pixeles);
        disco.Apply(false, true);
    }

    private void OnDestroy()
    {
        if (disco) Destroy(disco);
    }

    public void Jugar()
    {
        seleccionando = true;
        expedienteAbierto = false;
        errorCarga = false;
        seleccionado = RutaCampana.NivelDisponible;
    }

    public void Creditos() => Cargar(RutaCampana.Creditos);
    public void Salir() => Application.Quit();

    private void Cargar(string escena)
    {
        errorCarga = !RutaCampana.Cargar(escena);
        if (errorCarga) Debug.LogWarning($"La escena {escena} no está disponible en la compilación.");
    }

    private void Update()
    {
        if (!expedienteAbierto) return;
#if ENABLE_INPUT_SYSTEM
        var teclado = Keyboard.current;
        if (teclado != null && (teclado.escapeKey.wasPressedThisFrame || teclado.tabKey.wasPressedThisFrame))
            expedienteAbierto = false;
#elif ENABLE_LEGACY_INPUT_MANAGER
        if (Input.GetKeyDown(KeyCode.Escape) || Input.GetKeyDown(KeyCode.Tab))
            expedienteAbierto = false;
#endif
    }

    private void OnGUI()
    {
        var pantalla = new Rect(0f, 0f, Screen.width, Screen.height);
        float escala = Mathf.Max(.12f, Mathf.Min(Screen.width / 1280f, Screen.height / 720f));
        Preparar(escala);
        InterfazCampana.Caja(pantalla, TintaMadera);

        if (seleccionando)
        {
            var mapa = new Rect((pantalla.width - 1280f * escala) / 2f, (pantalla.height - 720f * escala) / 2f,
                1280f * escala, 720f * escala);
            bool mostrarExpediente = expedienteAbierto;
            bool habilitada = GUI.enabled;
            GUI.enabled = habilitada && !mostrarExpediente;
            Mapa(mapa, escala);
            GUI.enabled = habilitada;
            if (mostrarExpediente && interfaz.Expediente(seleccionado, DatosExpedienteFinal.EstaPruebaConfirmada))
                expedienteAbierto = false;
        }
        else
        {
            if (paisaje) GUI.DrawTexture(pantalla, paisaje, ScaleMode.ScaleAndCrop);
            InterfazCampana.Caja(pantalla, new Color(.10f,.065f,.08f,.18f));
            Portada(pantalla, escala);
        }
    }

    private void Portada(Rect pantalla, float u)
    {
        float centro = pantalla.width * .50f;
        float y = pantalla.height * .10f;
        Contorno(new Rect(centro - 400f * u, y, 800f * u, 100f * u), "FUGA DEL MISTI", titulo, 4f * u);
        Contorno(new Rect(centro - 205f * u, y + 96f * u, 410f * u, 35f * u),
            "AREQUIPA", numero, 2f * u);

        float ancho = 305f * u;
        var tabla = new Rect(centro - ancho * .5f, y + 158f * u, ancho, 57f * u);
        if (Tabla(tabla, "JUGAR", u)) Jugar();

        bool progreso = RutaCampana.NivelDisponible > 1 || RutaCampana.Completado(1);
        tabla.y += 70f * u;
        if (progreso)
        {
            if (Tabla(tabla, "CONTINUAR", u)) Cargar(RutaCampana.Escena(RutaCampana.NivelDisponible));
            tabla.y += 70f * u;
        }
        if (Tabla(tabla, "CRÉDITOS", u)) Creditos();
        tabla.y += 70f * u;
        if (Tabla(tabla, "SALIR", u)) Salir();
        if (errorCarga)
            Contorno(new Rect(centro - ancho, tabla.yMax + 12f * u, ancho * 2f, 35f * u), "Escena no disponible", texto, u);
    }

    private void Mapa(Rect area, float u)
    {
        GUI.BeginGroup(area);
        var local = new Rect(0f, 0f, area.width, area.height);
        if (mapaIlustrado) GUI.DrawTexture(local, mapaIlustrado, ScaleMode.StretchToFill);
        else if (paisaje) GUI.DrawTexture(local, paisaje, ScaleMode.ScaleAndCrop);
        Vector2 P(Vector2 p) => new(p.x * local.width, p.y * local.height);

        int actual = RutaCampana.NivelDisponible;
        for (int i = 0; i < Paradas.Length; i++)
        {
            int nivel = i + 1;
            Vector2 punto = P(Paradas[i]);
            float radio = 37f * u;
            bool habilitado = RutaCampana.Desbloqueado(nivel);
            Color color = RutaCampana.Completado(nivel) ? new Color(.22f,.43f,.28f) :
                habilitado ? new Color(.66f,.31f,.13f) : new Color(.40f,.37f,.30f);
            if (habilitado && nivel == actual)
                Sello(punto, radio + (7f + 3f * Mathf.Sin(Time.unscaledTime * 4f)) * u, new Color(1f,.80f,.34f,.62f));
            Sello(punto + Vector2.down * 2f * u, radio + 3f * u, TintaMadera);
            Sello(punto, radio, nivel == seleccionado || nivel == actual ? Oro : Marfil);
            Sello(punto, radio - 5f * u, color);
            Sello(punto - Vector2.up * 4f * u, radio - 9f * u, new Color(1f, .86f, .52f, .12f));
            var control = new Rect(punto.x - radio, punto.y - radio, radio * 2f, radio * 2f);
            if (habilitado)
                GUI.Label(control, nivel.ToString("00"), numero);
            else
            {
                Candado(punto - Vector2.up * 4f * u, u);
                GUI.Label(new Rect(control.x, punto.y + 7f * u, control.width, 16f * u), nivel.ToString("00"), texto);
            }
            if (GUI.Button(control, GUIContent.none, GUIStyle.none))
            {
                seleccionado = nivel;
                errorCarga = false;
            }
        }

        if (Tabla(new Rect(17f*u, local.height - 51f*u, 100f*u, 41f*u), "VOLVER", u))
        {
            seleccionando = false;
            errorCarga = false;
        }

        var carpeta = new Rect(local.width - 162f*u, local.height - 52f*u, 149f*u, 43f*u);
        if (BotonExpediente(carpeta, u))
        {
            interfaz.ReiniciarScroll();
            expedienteAbierto = true;
        }

        int elegido = Mathf.Clamp(seleccionado, 1, RutaCampana.TotalNiveles);
        var placa = new Rect(local.width * .46f, 17f*u, local.width * .52f, 94f*u);
        Madera(placa, u, false);
        var nombre = new Rect(placa.x + 18f*u, placa.y + 10f*u, placa.width - 152f*u, 31f*u);
        GUI.Label(nombre, $"{elegido:00}   {RutaCampana.Titulo(elegido)}", subtitulo);
        bool disponible = RutaCampana.Desbloqueado(elegido);
        string estado = errorCarga ? "Escena no disponible" :
            RutaCampana.Completado(elegido) && disponible ? "Completado · puedes volver a jugar" :
            disponible ? "Disponible" : $"Completa la ruta hasta el nivel {elegido - 1:00}";
        GUI.Label(new Rect(nombre.x, nombre.yMax, nombre.width, 27f*u), estado, texto);
        if (disponible && Tabla(new Rect(placa.xMax - 131f*u, placa.y + 23f*u, 114f*u, 45f*u), "JUGAR", u))
            Cargar(RutaCampana.Escena(elegido));
        GUI.EndGroup();
    }

    private bool BotonExpediente(Rect r, float u)
    {
        Color carpeta = r.Contains(Event.current.mousePosition)
            ? new Color(.90f,.64f,.32f) : new Color(.75f,.46f,.23f);
        InterfazCampana.Caja(new Rect(r.x, r.y + 5f*u, r.width, r.height - 3f*u), TintaMadera);
        InterfazCampana.Caja(new Rect(r.x + 5f*u, r.y, 52f*u, 11f*u), TintaMadera);
        InterfazCampana.Caja(new Rect(r.x + 7f*u, r.y + 2f*u, 47f*u, 12f*u), carpeta);
        InterfazCampana.Caja(new Rect(r.x + 2f*u, r.y + 8f*u, r.width - 4f*u, r.height - 10f*u), carpeta);
        return GUI.Button(new Rect(r.x, r.y + 4f*u, r.width, r.height - 4f*u), "EXPEDIENTE", numero);
    }

    private bool Tabla(Rect r, string nombre, float u)
    {
        Madera(r, u, r.Contains(Event.current.mousePosition));
        return GUI.Button(r, nombre, boton);
    }

    private static void Madera(Rect r, float u, bool iluminada)
    {
        Color baseMadera = iluminada ? new Color(.62f,.37f,.18f) : new Color(.46f,.25f,.13f);
        Color veta = iluminada ? new Color(.83f,.53f,.26f) : new Color(.64f,.39f,.20f);
        InterfazCampana.Caja(new Rect(r.x - 2*u, r.y + 7*u, r.width + 4*u, r.height - 5*u), TintaMadera);
        InterfazCampana.Caja(new Rect(r.x, r.y + 4*u, r.width, r.height - 8*u), baseMadera);
        InterfazCampana.Caja(new Rect(r.x + 6*u, r.y, r.width - 12*u, r.height - 2*u), baseMadera);
        InterfazCampana.Caja(new Rect(r.x + 8*u, r.y + 4*u, r.width - 16*u, 3*u), veta);
        for (int i = 0; i < 4; i++)
        {
            float ancho = r.width * (.13f + i * .045f);
            float x = i % 2 == 0 ? r.x + 11*u : r.xMax - ancho - 11*u;
            InterfazCampana.Caja(new Rect(x, r.y + (16f + 7f * i)*u, ancho, u), new Color(.94f,.59f,.31f,.24f));
        }
    }

    private void Sello(Vector2 punto, float radio, Color color)
    {
        Color previo = GUI.color;
        GUI.color = color;
        GUI.DrawTexture(new Rect(punto.x - radio, punto.y - radio, radio * 2, radio * 2), disco);
        GUI.color = previo;
    }

    private static void Candado(Vector2 punto, float u)
    {
        InterfazCampana.Caja(new Rect(punto.x - 6f*u, punto.y - 1f*u, 12f*u, 9f*u), Marfil);
        Segmento(punto + new Vector2(-4, 0)*u, punto + new Vector2(-4, -6)*u, 2f*u, Marfil);
        Segmento(punto + new Vector2(-4, -6)*u, punto + new Vector2(4, -6)*u, 2f*u, Marfil);
        Segmento(punto + new Vector2(4, -6)*u, punto + new Vector2(4, 0)*u, 2f*u, Marfil);
    }

    private static void Segmento(Vector2 a, Vector2 b, float grosor, Color color)
    {
        if (Event.current.type != EventType.Repaint) return;
        Matrix4x4 matriz = GUI.matrix;
        Vector2 dir = b - a;
        GUIUtility.RotateAroundPivot(Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg, a);
        InterfazCampana.Caja(new Rect(a.x, a.y - grosor * .5f, dir.magnitude + 1f, grosor), color);
        GUI.matrix = matriz;
    }

    private static void Contorno(Rect r, string contenido, GUIStyle estilo, float borde)
    {
        Color anterior = estilo.normal.textColor;
        estilo.normal.textColor = TintaMadera;
        GUI.Label(new Rect(r.x - borde, r.y, r.width, r.height), contenido, estilo);
        GUI.Label(new Rect(r.x + borde, r.y, r.width, r.height), contenido, estilo);
        GUI.Label(new Rect(r.x, r.y - borde, r.width, r.height), contenido, estilo);
        GUI.Label(new Rect(r.x, r.y + borde * 1.5f, r.width, r.height), contenido, estilo);
        estilo.normal.textColor = anterior;
        GUI.Label(r, contenido, estilo);
    }

    private void Preparar(float u)
    {
        if (texto != null && Mathf.Approximately(u, escalaAnterior)) return;
        escalaAnterior = u;
        titulo = Estilo(75f, u, TextAnchor.MiddleCenter, Oro);
        subtitulo = Estilo(26f, u, TextAnchor.MiddleLeft, Marfil);
        texto = Estilo(14f, u, TextAnchor.MiddleCenter, Marfil);
        boton = Estilo(22f, u, TextAnchor.MiddleCenter, Marfil);
        numero = Estilo(19f, u, TextAnchor.MiddleCenter, Marfil);
    }

    private static GUIStyle Estilo(float tamano, float u, TextAnchor ancla, Color color)
    {
        var estilo = new GUIStyle(GUI.skin.label)
        {
            fontSize = Mathf.Max(8, Mathf.RoundToInt(tamano * u)),
            fontStyle = FontStyle.Bold,
            alignment = ancla
        };
        estilo.normal.textColor = color;
        estilo.hover.textColor = color;
        estilo.active.textColor = color;
        return estilo;
    }
}
