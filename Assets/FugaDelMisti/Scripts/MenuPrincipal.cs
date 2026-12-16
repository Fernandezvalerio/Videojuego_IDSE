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
    [SerializeField] private Texture2D portadaIlustrada;
    [SerializeField] private Texture2D[] fichasIlustradas;
    [SerializeField] private AudioSource audioMenu;
    [SerializeField] private AudioClip clicMenu;
    [SerializeField] private Texture2D atlasLogos;
    [SerializeField] private Shader tratamientoSelector;
    [SerializeField] private Texture2D[] fondosNiveles;

    private static readonly Color TintaMadera = new(0.17f, 0.095f, 0.067f);
    private static readonly Color Marfil = new(1f, .94f, .77f);
    private static readonly Color Oro = new(1f, .72f, .30f);
    private static readonly Color Cian = new(.29f, .86f, 1f);
    private const float DuracionCambio = 1f;
    private const string ClaveMusica = "FugaDelMisti.Menu.VolumenMusica";
    internal const string ClaveEfectos = "FugaDelMisti.Menu.VolumenEfectos";

    private static readonly (string Titulo, string Capitulo, string Historia)[] Fichas =
    {
        ("Azoteas del Centro I", "La primera señal", "Un aviso anónimo lleva al Mensajero a los tejados de Arequipa. Entre movimientos sospechosos consigue la primera fotografía de residuos abandonados."),
        ("Azoteas del Centro II", "Una ruta vigilada", "Las pistas apuntan a una empresa de transporte. Mientras los guardias cierran las salidas, el Mensajero cruza las azoteas en busca de un documento que la vincule con los residuos."),
        ("Túneles del Sistema de Agua I", "Agua envenenada", "Los documentos conducen a los túneles de agua. Allí el Mensajero descubre vertidos clandestinos y busca una muestra que permita demostrar la contaminación."),
        ("Túneles del Sistema de Agua II", "El conducto secreto", "Un segundo conducto oculta registros y fotografías de los vertidos. El Mensajero debe salir por mantenimiento antes de que los guardias cierren el acceso."),
        ("Mercado y Zona de Reciclaje I", "La fachada", "La planta parece funcionar con normalidad, pero mezcla residuos peligrosos con materiales reciclables. Un manifiesto puede revelar los traslados que nunca se declararon."),
        ("Mercado y Zona de Reciclaje II", "Los documentos ocultos", "Entre la maquinaria, el Mensajero busca documentos que prueben quién conocía el destino de los residuos. La organización sospecha y activa la vigilancia."),
        ("Zona Industrial I", "El corazón de la operación", "Las instalaciones siguen activas de noche. Sus registros podrían probar que la empresa lleva meses ocultando parte de sus operaciones."),
        ("Zona Industrial II", "La prueba definitiva", "Dos archivos vinculan la planta con el transporte clandestino. El Mensajero debe recuperarlos mientras drones y maquinaria automatizada bloquean el camino."),
        ("Borde del Misti I", "El secreto de la montaña", "El rastro lleva a las laderas del Misti. Entre rocas y ráfagas, el Mensajero busca una fotografía del daño en una zona arqueológica."),
        ("Borde del Misti II", "Lo que intentaron destruir", "Los responsables intentan borrar sus registros. El Mensajero trepa entre ruinas para rescatar las pruebas de que la organización conocía el daño al patrimonio."),
        ("La Huida I", "El archivo principal", "En el centro de operaciones existe un archivo que conecta todas las pistas. El director descubre al Mensajero y ordena capturarlo antes de que lo saque."),
        ("La Huida II", "La verdad no puede ocultarse", "Con la alarma activada, el Mensajero corre hacia la última plataforma de extracción. Desde allí podrá transmitir el expediente a las autoridades.")
    };

    private static readonly Vector2[] ColumnasAtlas = { new(60, 380), new(434, 755), new(800, 1120), new(1157, 1483) };
    private static readonly Vector2[] FilasAtlas = { new(18, 332), new(347, 652), new(672, 964) };

    private System.Action accionPendiente;
    private float instanteAccion;
    private bool seleccionando;
    private bool expedienteAbierto;
    private bool opcionesAbiertas;
    private AudioSource fuenteEfectos;
    private readonly InterfazCampana interfaz = new InterfazCampana();
    private bool errorCarga;
    private int seleccionado;
    private GUIStyle titulo, texto, boton, numero;
    private GUIStyle tituloFicha, capituloFicha, relatoFicha, etiquetaFicha, botonFicha;
    private float escalaAnterior;
    private int nivelAnterior;
    private float inicioCambio;
    private Material tratamiento;
    private RenderTexture logos;
    private readonly RenderTexture[] fondos = new RenderTexture[RutaCampana.TotalNiveles];

    private void Awake()
    {
        if (menuOriginal) menuOriginal.gameObject.SetActive(false);
        if (audioMenu)
            audioMenu.volume = Mathf.Clamp01(PlayerPrefs.GetFloat(ClaveMusica, audioMenu.volume));
        if (clicMenu)
        {
            fuenteEfectos = gameObject.AddComponent<AudioSource>();
            fuenteEfectos.playOnAwake = false;
            fuenteEfectos.volume = Mathf.Clamp01(PlayerPrefs.GetFloat(ClaveEfectos, .19f));
        }
        if (!tratamientoSelector || !tratamientoSelector.isSupported) return;

        tratamiento = new Material(tratamientoSelector);
        if (atlasLogos)
            logos = Procesar(atlasLogos, atlasLogos.width, atlasLogos.height, new Vector4(0, 0, 1, 1), true);
    }

    private void OnDestroy()
    {
        if (tratamiento) Destroy(tratamiento);
        if (logos) Destroy(logos);
        foreach (var fondo in fondos)
            if (fondo) Destroy(fondo);
    }

    private RenderTexture Procesar(Texture origen, int ancho, int alto, Vector4 recorte, bool esAtlas)
    {
        var destino = new RenderTexture(ancho, alto, 0, RenderTextureFormat.ARGB32)
        {
            filterMode = FilterMode.Bilinear,
            wrapMode = TextureWrapMode.Clamp
        };
        tratamiento.SetVector("_Recorte", recorte);
        tratamiento.SetFloat("_Logos", esAtlas ? 1 : 0);
        RenderTexture activo = RenderTexture.active;
        Graphics.Blit(origen, destino, tratamiento);
        RenderTexture.active = activo;
        return destino;
    }

    private Texture Fondo(int nivel)
    {
        int indice = nivel - 1;
        if (fondosNiveles == null || indice >= fondosNiveles.Length || !fondosNiveles[indice])
            return paisaje;

        var origen = fondosNiveles[indice];
        if (!tratamiento) return origen;
        if (fondos[indice] && fondos[indice].IsCreated()) return fondos[indice];
        if (fondos[indice]) Destroy(fondos[indice]);

        // Las dos referencias de las azoteas ya traen texto y botones impresos en los bordes.
        Vector4 recorte = nivel == 1 ? new Vector4(0, .18f, .65f, .82f) :
            nivel == 2 ? new Vector4(0, .15f, .66f, .63f) : new Vector4(0, 0, 1, 1);
        float altoVisible = recorte.z * origen.width / (origen.height * (16f / 9f));
        if (altoVisible < recorte.w)
        {
            recorte.y += (recorte.w - altoVisible) * .5f;
            recorte.w = altoVisible;
        }
        else
        {
            float anchoVisible = recorte.w * origen.height * (16f / 9f) / origen.width;
            recorte.x += (recorte.z - anchoVisible) * .5f;
            recorte.z = anchoVisible;
        }
        fondos[indice] = Procesar(origen, 960, 540, recorte, false);
        return fondos[indice];
    }

    public void Jugar()
    {
        seleccionando = true;
        expedienteAbierto = false;
        errorCarga = false;
        seleccionado = 1;
        nivelAnterior = portadaIlustrada ? 0 : seleccionado;
        inicioCambio = Time.unscaledTime;
    }

    public void Creditos() => Cargar(RutaCampana.Creditos);
    public void Salir() => DespuesDelClic(() => Application.Quit());

    private void Cargar(string escena) => DespuesDelClic(() =>
    {
        errorCarga = !RutaCampana.Cargar(escena);
        if (errorCarga) Debug.LogWarning($"La escena {escena} no está disponible en la compilación.");
    });

    private void DespuesDelClic(System.Action accion)
    {
        if (accionPendiente != null) return;
        accionPendiente = accion;
        instanteAccion = Time.unscaledTime + .09f;
    }

    private bool Pulsado(bool botonPulsado)
    {
        if (!botonPulsado || accionPendiente != null) return false;
        ReproducirClic();
        return true;
    }

    private void ReproducirClic()
    {
        if (fuenteEfectos && clicMenu) fuenteEfectos.PlayOneShot(clicMenu);
    }

    private void Update()
    {
        if (accionPendiente != null)
        {
            if (Time.unscaledTime < instanteAccion) return;
            var accion = accionPendiente;
            accionPendiente = null;
            accion();
            return;
        }
        if (!seleccionando && !expedienteAbierto && !opcionesAbiertas) return;
#if ENABLE_INPUT_SYSTEM
        var teclado = Keyboard.current;
        if (teclado == null) return;
        TeclasSelector(teclado.escapeKey.wasPressedThisFrame, teclado.tabKey.wasPressedThisFrame,
            teclado.leftArrowKey.wasPressedThisFrame, teclado.rightArrowKey.wasPressedThisFrame);
#elif ENABLE_LEGACY_INPUT_MANAGER
        TeclasSelector(Input.GetKeyDown(KeyCode.Escape), Input.GetKeyDown(KeyCode.Tab),
            Input.GetKeyDown(KeyCode.LeftArrow), Input.GetKeyDown(KeyCode.RightArrow));
#endif
    }

    private void TeclasSelector(bool volver, bool expediente, bool izquierda, bool derecha)
    {
        if (opcionesAbiertas)
        {
            if (volver) CerrarOpciones();
            return;
        }
        if (expediente && (seleccionando || expedienteAbierto))
        {
            AlternarExpediente();
            return;
        }
        if (volver)
        {
            if (expedienteAbierto) expedienteAbierto = false;
            else if (seleccionando) Volver();
            return;
        }
        if (expedienteAbierto || !seleccionando) return;
        if (izquierda) CambiarNivel(-1);
        else if (derecha) CambiarNivel(1);
    }

    private void OnGUI()
    {
        var pantalla = new Rect(0f, 0f, Screen.width, Screen.height);
        float escala = Mathf.Max(.12f, Mathf.Min(Screen.width / 1280f, Screen.height / 720f));
        Preparar(escala);
        InterfazCampana.Caja(pantalla, new Color(.015f,.035f,.08f));
        var marco = new Rect((pantalla.width - 1280f * escala) / 2f, (pantalla.height - 720f * escala) / 2f,
            1280f * escala, 720f * escala);

        bool mostrarExpediente = expedienteAbierto;
        bool mostrarOpciones = opcionesAbiertas;
        bool habilitada = GUI.enabled;
        GUI.enabled = habilitada && !mostrarExpediente && !mostrarOpciones;

        if (seleccionando) Selector(marco, escala);
        else if (portadaIlustrada) PortadaIlustrada(marco);
        else
        {
            if (paisaje) GUI.DrawTexture(pantalla, paisaje, ScaleMode.ScaleAndCrop);
            InterfazCampana.Caja(pantalla, new Color(.10f,.065f,.08f,.18f));
            Portada(pantalla, escala);
        }

        GUI.enabled = habilitada;
        int nivelExpediente = seleccionando ? seleccionado : RutaCampana.NivelDisponible;
        if (mostrarExpediente && interfaz.Expediente(nivelExpediente, DatosExpedienteFinal.EstaPruebaConfirmada, sonar: ReproducirClic))
            expedienteAbierto = false;
        if (mostrarOpciones) Opciones(marco, escala);
    }

    private static Rect ZonaIlustrada(Rect marco, float x, float y, float ancho, float alto) => new(
        marco.x + x * marco.width / 1672f, marco.y + y * marco.height / 941f,
        ancho * marco.width / 1672f, alto * marco.height / 941f);

    private void PortadaIlustrada(Rect marco)
    {
        GUI.DrawTexture(marco, portadaIlustrada, ScaleMode.StretchToFill);
        bool Boton(float x, float y, float ancho, float alto, string etiqueta)
        {
            Rect zona = ZonaIlustrada(marco, x, y, ancho, alto);
            if (GUI.enabled && accionPendiente == null && zona.Contains(Event.current.mousePosition))
                InterfazCampana.Caja(zona, new Color(.27f,.79f,1f,.08f));
            return Pulsado(GUI.Button(zona, new GUIContent("", etiqueta), GUIStyle.none));
        }

        if (Boton(47, 266, 492, 111, "Jugar")) Jugar();
        int siguiente = RutaCampana.NivelParaContinuar;
        bool progreso = RutaCampana.PuedeContinuar;
        bool habilitada = GUI.enabled;
        GUI.enabled = habilitada && progreso;
        if (!progreso)
            InterfazCampana.Caja(ZonaIlustrada(marco, 56, 398, 452, 94), new Color(.015f,.03f,.07f,.56f));
        if (Boton(56, 398, 452, 94, "Continuar")) Cargar(RutaCampana.Escena(siguiente));
        GUI.enabled = habilitada;
        if (Boton(55, 515, 463, 92, "Expediente")) AlternarExpediente();
        if (Boton(55, 630, 463, 93, "Opciones")) opcionesAbiertas = true;
        if (Boton(69, 809, 208, 62, "Créditos")) Creditos();
        if (Boton(301, 809, 194, 62, "Salir")) Salir();
        if (errorCarga)
            GUI.Label(ZonaIlustrada(marco, 52, 879, 460, 34), "Escena no disponible", texto);
    }

    private void Opciones(Rect marco, float u)
    {
        InterfazCampana.Caja(new Rect(0, 0, Screen.width, Screen.height), new Color(0, 0, 0, .62f));
        var panel = new Rect(marco.center.x - 235*u, marco.center.y - 150*u, 470*u, 300*u);
        InterfazCampana.Caja(panel, new Color(.025f,.075f,.16f,.98f));
        InterfazCampana.Caja(new Rect(panel.x, panel.y, panel.width, 2*u), Cian);
        GUI.Label(new Rect(panel.x + 30*u, panel.y + 16*u, 410*u, 52*u), "Opciones de audio", capituloFicha);

        if (audioMenu)
            audioMenu.volume = ControlVolumen(panel, u, 82, "Música", audioMenu.volume, ClaveMusica);
        if (fuenteEfectos)
            fuenteEfectos.volume = ControlVolumen(panel, u, 156, "Efectos", fuenteEfectos.volume, ClaveEfectos);
        if (BotonSelector(new Rect(panel.x + 310*u, panel.y + 242*u, 130*u, 40*u), "Volver", u))
            CerrarOpciones();
    }

    private float ControlVolumen(Rect panel, float u, float y, string nombre, float volumen, string clave)
    {
        GUI.Label(new Rect(panel.x + 30*u, panel.y + y*u, 410*u, 25*u),
            $"{nombre} · {Mathf.RoundToInt(volumen * 100f)}%", etiquetaFicha);
        float valor = GUI.HorizontalSlider(new Rect(panel.x + 30*u, panel.y + (y + 33)*u, 410*u, 24*u), volumen, 0f, 1f);
        if (!Mathf.Approximately(volumen, valor)) PlayerPrefs.SetFloat(clave, valor);
        return valor;
    }

    private void CerrarOpciones()
    {
        opcionesAbiertas = false;
        PlayerPrefs.Save();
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

        bool progreso = RutaCampana.PuedeContinuar;
        tabla.y += 70f * u;
        if (progreso)
        {
            if (Tabla(tabla, "CONTINUAR", u)) Cargar(RutaCampana.Escena(RutaCampana.NivelParaContinuar));
            tabla.y += 70f * u;
        }
        if (Tabla(tabla, "CRÉDITOS", u)) Creditos();
        tabla.y += 70f * u;
        if (Tabla(tabla, "SALIR", u)) Salir();
        if (errorCarga)
            Contorno(new Rect(centro - ancho, tabla.yMax + 12f * u, ancho * 2f, 35f * u), "Escena no disponible", texto, u);
    }

    private void Selector(Rect area, float u)
    {
        GUI.BeginGroup(area);
        int nivelDibujado = seleccionado;
        float avance = AvanceCambio();
        float mezcla = Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(.23f, .77f, avance));
        if (avance < 1f)
        {
            if (nivelAnterior == 0)
                GUI.DrawTexture(new Rect(0, 0, area.width, area.height), portadaIlustrada, ScaleMode.StretchToFill);
            else DibujarFicha(nivelAnterior, 0f, area, u, 1f);
        }

        float direccion = Mathf.Sign(nivelDibujado - nivelAnterior);
        float desplazamiento = direccion * 54f * u * (1f - mezcla);
        DibujarFicha(nivelDibujado, desplazamiento, area, u, mezcla);

        if (avance < 1f)
        {
            float oscuridad = Mathf.SmoothStep(0f, 1f, 1f - Mathf.Abs(2f * avance - 1f));
            InterfazCampana.Caja(new Rect(0f, 0f, area.width, area.height), new Color(0f, 0f, 0f, oscuridad));
            GUI.EndGroup();
            return;
        }

        if (FichaIlustrada(nivelDibujado))
        {
            ControlesFichaIlustrada(area, nivelDibujado);
            GUI.EndGroup();
            return;
        }

        InterfazCampana.Caja(new Rect(0, 624*u, area.width, 96*u), new Color(.015f,.035f,.08f,.93f));
        InterfazCampana.Caja(new Rect(36*u, 624*u, 1208*u, u), new Color(.29f,.86f,1f,.45f));
        if (BotonSelector(new Rect(46*u, 650*u, 114*u, 44*u), "Volver", u)) Volver();
        if (Flecha(new Rect(483*u, 650*u, 52*u, 44*u), -1, u)) CambiarNivel(-1);
        GUI.Label(new Rect(536*u, 650*u, 208*u, 44*u), $"{seleccionado:00} / {RutaCampana.TotalNiveles:00}", botonFicha);
        if (Flecha(new Rect(745*u, 650*u, 52*u, 44*u), 1, u)) CambiarNivel(1);
        if (BotonSelector(new Rect(1075*u, 650*u, 159*u, 44*u), "    Expediente", u)) AlternarExpediente();
        InterfazCampana.Caja(new Rect(1092*u, 666*u, 7*u, 4*u), Cian);
        InterfazCampana.Caja(new Rect(1092*u, 669*u, 16*u, 10*u), Cian);

        if (nivelDibujado != seleccionado)
        {
            GUI.EndGroup();
            return;
        }

        bool habilitada = GUI.enabled;
        bool disponible = RutaCampana.Desbloqueado(seleccionado);
        GUI.enabled = habilitada && disponible;
        string accion = RutaCampana.Completado(seleccionado) && disponible ? "Volver a jugar" :
            disponible ? "Iniciar nivel" : "Bloqueado";
        if (BotonSelector(new Rect(720*u, 496*u, 241*u, 50*u), accion, u, disponible))
            Cargar(RutaCampana.Escena(seleccionado));
        if (!disponible) Candado(new Vector2(743*u, 521*u), u);
        GUI.enabled = habilitada;
        GUI.EndGroup();
    }

    private Texture2D FichaIlustrada(int nivel) =>
        fichasIlustradas != null && nivel >= 1 && nivel <= fichasIlustradas.Length
            ? fichasIlustradas[nivel - 1] : null;

    private void ControlesFichaIlustrada(Rect area, int nivel)
    {
        // Las áreas de clic siguen la posición de los botones impresos en cada ficha.
        var marco = new Rect(0, 0, area.width, area.height);
        Rect Zona(float x, float y, float ancho, float alto) => ZonaIlustrada(marco, x, y, ancho, alto);

        (Rect anterior, Rect siguiente) flechas = nivel switch
        {
            1 => (Rect.zero, Zona(834, 425, 82, 104)),
            2 => (Zona(223, 429, 81, 102), Zona(892, 429, 79, 102)),
            3 => (Zona(341, 397, 79, 100), Zona(880, 397, 80, 100)),
            4 => (Zona(339, 389, 84, 109), Zona(891, 389, 83, 109)),
            5 => (Zona(322, 417, 84, 109), Zona(876, 416, 83, 109)),
            6 => (Zona(340, 417, 82, 102), Zona(850, 417, 81, 102)),
            7 => (Zona(334, 397, 82, 104), Zona(879, 399, 79, 101)),
            8 => (Zona(373, 400, 77, 101), Zona(872, 400, 78, 101)),
            9 or 10 => (Zona(334, 416, 79, 103), Zona(877, 416, 79, 103)),
            11 or 12 => (Zona(244, 407, 81, 103), Zona(841, 407, 80, 103)),
            _ => (Rect.zero, Rect.zero)
        };
        if (nivel > 1 && Pulsado(GUI.Button(flechas.anterior, GUIContent.none, GUIStyle.none)))
            CambiarNivel(-1);
        if (nivel < RutaCampana.TotalNiveles && Pulsado(GUI.Button(flechas.siguiente, GUIContent.none, GUIStyle.none)))
            CambiarNivel(1);
        Rect volver = nivel == 1 ? Zona(25, 844, 233, 76) : Zona(28, 848, 228, 79);
        if (Pulsado(GUI.Button(volver, GUIContent.none, GUIStyle.none)))
            Volver();

        Rect iniciar = nivel <= 2 ? Zona(1264, 841, 379, 88) : Zona(1280, 844, 365, 85);
        if (!RutaCampana.Desbloqueado(nivel))
        {
            InterfazCampana.Caja(Zona(1325, 865, 269, 44), new Color(.018f, .057f, .13f));
            Candado(Zona(1347, 886, 0, 0).position, area.width / 1280f);
            GUI.Label(Zona(1364, 865, 220, 44), "Bloqueado", botonFicha);
        }
        else if (Pulsado(GUI.Button(iniciar, GUIContent.none, GUIStyle.none)))
        {
            Cargar(RutaCampana.Escena(nivel));
        }

        if (errorCarga)
            GUI.Label(Zona(1280, 924, 365, 17), "Escena no disponible", texto);
    }

    private void DibujarFicha(int nivel, float x, Rect area, float u, float opacidad)
    {
        Rect R(float izquierda, float arriba, float ancho, float alto) =>
            new(x + izquierda*u, arriba*u, ancho*u, alto*u);

        Color colorAnterior = GUI.color;
        GUI.color = new Color(colorAnterior.r, colorAnterior.g, colorAnterior.b, colorAnterior.a * opacidad);
        void CajaFicha(Rect rect, Color color)
        {
            color.a *= opacidad;
            InterfazCampana.Caja(rect, color);
        }

        Rect marco = new(x, 0, area.width, area.height);
        var fichaIlustrada = FichaIlustrada(nivel);
        if (fichaIlustrada)
        {
            GUI.DrawTexture(marco, fichaIlustrada, ScaleMode.StretchToFill);
            GUI.color = colorAnterior;
            return;
        }

        var fondo = Fondo(nivel);
        if (fondo) GUI.DrawTexture(marco, fondo, ScaleMode.ScaleAndCrop);
        CajaFicha(marco, new Color(.025f,.05f,.12f,.32f));
        GUI.Label(R(46, 32, 300, 40), "FUGA DEL MISTI", etiquetaFicha);

        Texture atlas = logos ? (Texture)logos : atlasLogos;
        if (atlas)
        {
            Vector2 columna = ColumnasAtlas[(nivel - 1) % 4];
            Vector2 fila = FilasAtlas[(nivel - 1) / 4];
            var uv = new Rect(columna.x / 1536f, 1f - fila.y / 1024f,
                (columna.y - columna.x) / 1536f, (fila.y - fila.x) / 1024f);
            float alto = 384f * (fila.y - fila.x) / (columna.y - columna.x);
            GUI.DrawTextureWithTexCoords(R(137, 350 - alto * .5f, 384, alto), atlas, uv);
        }

        var ficha = Fichas[nivel - 1];
        CajaFicha(R(690, 116, 544, 466), new Color(.018f,.057f,.13f,.94f));
        CajaFicha(R(690, 116, 3, 466), Cian);
        CajaFicha(R(693, 116, 290, 2), Cian);
        GUI.Label(R(720, 142, 478, 30), $"NIVEL {nivel:00}", etiquetaFicha);
        GUI.Label(R(720, 176, 478, 95), ficha.Titulo, tituloFicha);
        CajaFicha(R(720, 286, 478, 1), new Color(.29f,.86f,1f,.45f));
        GUI.Label(R(720, 302, 478, 44), ficha.Capitulo, capituloFicha);
        GUI.Label(R(720, 354, 478, 112), ficha.Historia, relatoFicha);
        string estado = errorCarga && nivel == seleccionado ? "Escena no disponible" :
            !RutaCampana.Desbloqueado(nivel) ? $"Completa el nivel {nivel - 1:00} para desbloquearlo" :
            RutaCampana.Completado(nivel) ? "Nivel completado" : "Nivel disponible";
        GUI.Label(R(720, 550, 478, 23), estado, etiquetaFicha);
        GUI.color = colorAnterior;
    }

    private float AvanceCambio() => nivelAnterior == seleccionado ? 1f :
        Mathf.Clamp01((Time.unscaledTime - inicioCambio) / DuracionCambio);

    private void CambiarNivel(int paso)
    {
        int destino = Mathf.Clamp(seleccionado + paso, 1, RutaCampana.TotalNiveles);
        if (destino == seleccionado || AvanceCambio() < 1f) return;
        nivelAnterior = seleccionado;
        seleccionado = destino;
        inicioCambio = Time.unscaledTime;
        errorCarga = false;
    }

    private void Volver()
    {
        seleccionando = false;
        errorCarga = false;
    }

    private void AlternarExpediente()
    {
        expedienteAbierto = !expedienteAbierto;
        if (expedienteAbierto) interfaz.ReiniciarExpediente();
    }

    private bool Flecha(Rect r, int paso, float u)
    {
        bool habilitada = GUI.enabled;
        int destino = seleccionado + paso;
        GUI.enabled = habilitada && destino >= 1 && destino <= RutaCampana.TotalNiveles && AvanceCambio() >= 1f;
        Color color = GUI.enabled ? Cian : new Color(.43f,.53f,.64f,.52f);
        if (GUI.enabled && r.Contains(Event.current.mousePosition))
            InterfazCampana.Caja(r, new Color(.14f,.42f,.62f,.48f));
        bool pulsada = Pulsado(GUI.Button(r, new GUIContent("", paso < 0 ? "Nivel anterior" : "Nivel siguiente"), GUIStyle.none));
        Vector2 punta = r.center + new Vector2(paso * 6f * u, 0);
        Segmento(punta, r.center + new Vector2(-paso * 5f, -10f) * u, 3f*u, color);
        Segmento(punta, r.center + new Vector2(-paso * 5f, 10f) * u, 3f*u, color);
        GUI.enabled = habilitada;
        return pulsada;
    }

    private bool BotonSelector(Rect r, string nombre, float u, bool principal = false)
    {
        bool resaltado = GUI.enabled && r.Contains(Event.current.mousePosition);
        Color borde = GUI.enabled ? Cian : new Color(.44f,.56f,.67f,.55f);
        InterfazCampana.Caja(r, borde);
        InterfazCampana.Caja(new Rect(r.x + u, r.y + u, r.width - 2*u, r.height - 2*u),
            resaltado ? new Color(.10f,.36f,.54f) : principal ? new Color(.05f,.24f,.43f) : new Color(.04f,.13f,.24f));
        return Pulsado(GUI.Button(r, nombre, botonFicha));
    }

    private bool Tabla(Rect r, string nombre, float u)
    {
        Madera(r, u, r.Contains(Event.current.mousePosition));
        return Pulsado(GUI.Button(r, nombre, boton));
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
        texto = Estilo(14f, u, TextAnchor.MiddleCenter, Marfil);
        boton = Estilo(22f, u, TextAnchor.MiddleCenter, Marfil);
        numero = Estilo(19f, u, TextAnchor.MiddleCenter, Marfil);
        tituloFicha = Estilo(39f, u, TextAnchor.MiddleLeft, Color.white);
        tituloFicha.wordWrap = true;
        capituloFicha = Estilo(26f, u, TextAnchor.MiddleLeft, Cian);
        relatoFicha = Estilo(23f, u, TextAnchor.UpperLeft, new Color(.89f,.95f,1f));
        relatoFicha.fontStyle = FontStyle.Normal;
        relatoFicha.wordWrap = true;
        etiquetaFicha = Estilo(17f, u, TextAnchor.MiddleLeft, Cian);
        botonFicha = Estilo(19f, u, TextAnchor.MiddleCenter, Color.white);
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
