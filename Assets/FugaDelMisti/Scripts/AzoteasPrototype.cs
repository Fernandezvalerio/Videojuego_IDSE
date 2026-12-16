using UnityEngine;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

namespace FugaDelMisti
{
    [RequireComponent(typeof(CharacterController))]
    public sealed class AzoteasPrototype : MonoBehaviour
    {
        [Range(1, 9)] public int nivel = 1;
        [SerializeField] private Texture2D comicPrologo;
        [SerializeField] private Texture2D comicCapitulo;
        [SerializeField] private AudioClip musicaHistoria;
        [SerializeField] private AudioSource musicaNivel;
        private PrologoCampana prologo;
        private float entradaDesdeComic;
        public Collider documento;
        public Transform hoja;
        public Transform vapor;
        public Renderer avisoVapor;
        public Collider zonaVapor;
        public float limiteCamara = 29f;
        private bool documentoObtenido;
        private readonly InterfazCampana interfaz = new InterfazCampana();
        private Camera camaraHud;
        private bool controles;

        private static readonly string[] Pruebas =
        {
            "PR-001 · Fotografía de residuos",
            "PR-002 · Fotografía del vertido",
            "PR-004 · Muestra de agua",
            "PR-005 · Fotografía del contenedor sellado",
            "PR-006 · Muestra del colector",
            "PR-007 · Registro de la planta",
            "PR-008 · Registro industrial",
            "PR-009 · Archivo digital",
            "PR-010 · Fotografía de afectación arqueológica"
        };

        private const string Guia = "PR-003 · Guía de transporte";
        private string SaveKey => Clave(nivel);
        private static string Clave(int n) => RutaCampana.ClaveCompletado(n);
        private bool Requisitos => collected && (documento == null || documentoObtenido);

        [System.Serializable] public class Compuerta { public Transform hoja; public float desfase; }
        [System.Serializable] public class Purga { public Transform vapor; public Renderer aviso; public Collider zona; public float desfase; }

        public float velocidadGuardia = 1.65f;
        public float amplitudGuardia = 1.45f;
        public float consumoCombustible = 0.1f;
        public float velocidadTunel = 1f;
        public Collider[] guardiasExtra;
        public Collider[] bateriasExtra;
        public Transform[] puntosControl;
        public Compuerta[] compuertasExtra;
        public Purga[] purgasExtra;

        public Transform cameraRig;
        public Collider evidence;
        public Collider battery;
        public Collider extraction;
        public Collider guard;

        private CharacterController controller;
        private AudioSource audioSource;
        private AudioSource audioSFX;

        [Header("Efectos de Sonido (SFX)")]
        public AudioClip sonidoImpulso;
        public AudioClip sonidoSalto;
        public AudioClip sonidoBateria;
        public AudioClip sonidoPrueba;
        public AudioClip sonidoGolpe;
        public AudioClip sonidoVictoria;

        private Vector3 spawn;
        private Vector3 spawnInicial;
        private Vector3 guardOrigin;
        private Vector3[] guardiasExtraOrigen;
        private int puntoActual;
        private float verticalSpeed;
        private float fuel;
        private float elapsed;
        private float immunityUntil;
        private float noticeUntil;
        private int score;
        private int hits;
        private bool collected;
        private bool paused;
        private bool journal;
        private bool captured;
        private bool completed;
        private string notice;
        public bool SimulacionDetenida => prologo != null || entradaDesdeComic > 0f || paused || journal || controles || captured || completed;
        public float VelocidadVertical => verticalSpeed;
        public bool ImpulsoActivo => elapsed < boostUntil;
        private float boostUntil;

        private void Start()
        {
            controller = GetComponent<CharacterController>();
            audioSource = GetComponent<AudioSource>();
            audioSFX = gameObject.AddComponent<AudioSource>();

            spawn = transform.position;
            spawnInicial = spawn;
            guardOrigin = guard != null ? guard.transform.position : transform.position;

            guardiasExtra = guardiasExtra ?? new Collider[0];
            bateriasExtra = bateriasExtra ?? new Collider[0];
            puntosControl = puntosControl ?? new Transform[0];
            compuertasExtra = compuertasExtra ?? new Compuerta[0];
            purgasExtra = purgasExtra ?? new Purga[0];

            guardiasExtraOrigen = new Vector3[guardiasExtra.Length];
            for (int i = 0; i < guardiasExtra.Length; i++)
                guardiasExtraOrigen[i] = guardiasExtra[i] != null ? guardiasExtra[i].transform.position : Vector3.zero;

            camaraHud = cameraRig ? cameraRig.GetComponent<Camera>() : null;
            AmbientacionCampana.Instalar(this, nivel, limiteCamara);
            Restart();
            RutaCampana.RegistrarNivelJugado(nivel);
            Texture2D primeraPagina = nivel == 1 && comicPrologo ? comicPrologo : comicCapitulo;
            if (primeraPagina)
            {
                var paginas = primeraPagina != comicCapitulo && comicCapitulo
                    ? new[] { primeraPagina, comicCapitulo } : new[] { primeraPagina };
                prologo = new PrologoCampana(gameObject, musicaNivel, musicaHistoria, $"Empezar nivel {nivel}", true, paginas);
            }
        }

        private void TerminarHistoria()
        {
            prologo?.Dispose();
            prologo = null;
        }

        private void OnDisable() => TerminarHistoria();

        private void Update()
        {
            if (prologo != null)
            {
                prologo.Avanzar(Time.unscaledDeltaTime);
                return;
            }
            if (entradaDesdeComic > 0f)
            {
                entradaDesdeComic = Mathf.MoveTowards(entradaDesdeComic, 0f, Time.unscaledDeltaTime / PrologoCampana.DuracionFundido);
                return;
            }
#if ENABLE_INPUT_SYSTEM
            Keyboard keyboard = Keyboard.current;
            if (keyboard == null)
                return;

            bool pausePressed = keyboard.escapeKey.wasPressedThisFrame;
            bool journalPressed = keyboard.tabKey.wasPressedThisFrame;
            bool controlesPressed = keyboard.mKey.wasPressedThisFrame;
            bool jumpPressed = keyboard.spaceKey.wasPressedThisFrame;
            bool boostPressed = keyboard.leftShiftKey.wasPressedThisFrame ||
                keyboard.rightShiftKey.wasPressedThisFrame;
            bool interact = keyboard.eKey.wasPressedThisFrame || keyboard.fKey.wasPressedThisFrame;
            float direction = Axis(keyboard.aKey.isPressed || keyboard.leftArrowKey.isPressed,
                keyboard.dKey.isPressed || keyboard.rightArrowKey.isPressed);
#elif ENABLE_LEGACY_INPUT_MANAGER
            bool pausePressed = Input.GetKeyDown(KeyCode.Escape);
            bool journalPressed = Input.GetKeyDown(KeyCode.Tab);
            bool controlesPressed = Input.GetKeyDown(KeyCode.M);
            bool jumpPressed = Input.GetKeyDown(KeyCode.Space);
            bool boostPressed = Input.GetKeyDown(KeyCode.LeftShift) || Input.GetKeyDown(KeyCode.RightShift);
            bool interact = Input.GetKeyDown(KeyCode.E) || Input.GetKeyDown(KeyCode.F);
            float direction = Axis(Input.GetKey(KeyCode.A) || Input.GetKey(KeyCode.LeftArrow),
                Input.GetKey(KeyCode.D) || Input.GetKey(KeyCode.RightArrow));
#else
            bool pausePressed = false, journalPressed = false, controlesPressed = false, jumpPressed = false;
            bool boostPressed = false, interact = false;
            float direction = 0f;
#endif
            if (captured || completed)
                return;

            if (pausePressed)
            {
                if (controles) controles = false;
                else if (journal)
                    journal = false;
                else
                    paused = !paused;
            }

            if (controlesPressed)
            {
                controles = !controles;
                journal = false;
                return;
            }

            if (journalPressed && !paused && !controles)
            {
                journal = !journal;
                if (journal) interfaz.ReiniciarExpediente();
            }

            if (paused || journal || controles) return;

            float dt = Time.deltaTime;
            elapsed += dt;
            fuel = Mathf.Max(0f, fuel - consumoCombustible * dt);
            ActualizarTunel();

            if (guard != null)
                guard.transform.position = guardOrigin + Vector3.right * (Mathf.Sin(elapsed * velocidadGuardia) * amplitudGuardia);

            for (int i = 0; i < guardiasExtra.Length; i++)
            {
                if (guardiasExtra[i] != null)
                    guardiasExtra[i].transform.position = guardiasExtraOrigen[i] +
                        Vector3.right * (Mathf.Sin(elapsed * velocidadGuardia * (1f + 0.15f * (i % 2)) + 1.7f * (i + 1)) * amplitudGuardia);
            }

            if (controller.isGrounded && verticalSpeed < 0f)
            
            {
              if (jumpPressed)
              {
                  verticalSpeed = 8.7f;
                  ReproducirEfecto(sonidoSalto);
              }
              else
              {
                  verticalSpeed = -2f;
              }
            }

            if (boostPressed && fuel >= 0.5f)
            {
                fuel -= 0.5f;
                verticalSpeed = 7.2f;
                boostUntil = elapsed + 0.32f;
                ReproducirEfecto(sonidoImpulso);
            }

            verticalSpeed = Mathf.Max(-26f, verticalSpeed - 19f * dt);
            CollisionFlags collisions = controller.Move(new Vector3(direction * 6f, verticalSpeed, 0f) * dt);
            if ((collisions & CollisionFlags.Above) != 0)
                verticalSpeed = Mathf.Min(0f, verticalSpeed);

            if (audioSource != null)
            {
                if (controller.isGrounded && Mathf.Abs(direction) > 0.01f)
                {
                    if (!audioSource.isPlaying)
                        audioSource.Play();
                }
                else
                {
                    audioSource.Stop();
                }
            }

            if (transform.position.y < -5f)
            {
                ApplyDamage();
                if (!captured)
                    Respawn();
                return;
            }

            Bounds playerBounds = controller.bounds;
            if (HayPeligro(playerBounds) && elapsed >= immunityUntil)
            {
                ApplyDamage();
                if (captured)
                    return;
            }

            RecogerBateria(battery, playerBounds);
            foreach (Collider extra in bateriasExtra)
                RecogerBateria(extra, playerBounds);

            for (int i = puntoActual; i < puntosControl.Length; i++)
            {
                if (puntosControl[i] == null) continue;
                if (transform.position.x < puntosControl[i].position.x) break;
                puntoActual = i + 1;
                spawn = puntosControl[i].position;
                Notify("Punto de control alcanzado.");
            }

            if (!interact)
                return;

            if (!collected && evidence != null && evidence.bounds.Intersects(playerBounds))
            {
                collected = true;
                evidence.gameObject.SetActive(false);
                ReproducirEfecto(sonidoPrueba);
                Notify("Prueba agregada al expediente.");
            }
            else if (documento && !documentoObtenido && documento.bounds.Intersects(playerBounds))
            {
                documentoObtenido = true;
                documento.gameObject.SetActive(false);
                ReproducirEfecto(sonidoPrueba);
                Notify("Guía de transporte incorporada.");
            }
            else if (extraction != null && extraction.bounds.Intersects(playerBounds))
            {
                if (!Requisitos)
                {
                    Notify("Falta: " + (!collected ? Pruebas[nivel - 1] : Guia));
                    return;
                }

                PlayerPrefs.SetFloat(SaveKey + ".fuel", fuel);
                PlayerPrefs.SetInt(SaveKey, 1);
                PlayerPrefs.Save();
                ReproducirEfecto(sonidoVictoria);
                completed = true;
            }
        }

        private void LateUpdate()
        {
            if (cameraRig == null)
                return;

            Vector3 target = new Vector3(Mathf.Clamp(transform.position.x + 3f, 6f, limiteCamara), 5.4f, -16f);
            cameraRig.position = Vector3.Lerp(cameraRig.position, target, 1f - Mathf.Exp(-6f * Time.unscaledDeltaTime));
        }

        private static float Axis(bool left, bool right)
        {
            return (right ? 1f : 0f) - (left ? 1f : 0f);
        }

        private bool HayPeligro(Bounds jugador)
        {
            if (guard != null && guard.gameObject.activeInHierarchy && guard.bounds.Intersects(jugador)) return true;
            foreach (Collider g in guardiasExtra)
                if (g != null && g.gameObject.activeInHierarchy && g.bounds.Intersects(jugador)) return true;
            if (zonaVapor && vapor != null && vapor.gameObject.activeSelf && zonaVapor.bounds.Intersects(jugador)) return true;
            foreach (Purga p in purgasExtra)
                if (p.zona && p.vapor && p.vapor.gameObject.activeSelf && p.zona.bounds.Intersects(jugador)) return true;
            return false;
        }

        private void RecogerBateria(Collider bateria, Bounds jugador)
        {
            if (bateria == null || !bateria.gameObject.activeSelf || !bateria.bounds.Intersects(jugador)) return;
            fuel = Mathf.Min(10f, fuel + 2f);
            bateria.gameObject.SetActive(false);
            ReproducirEfecto(sonidoBateria);
            Notify("Batería recogida.");
        }

        private void ApplyDamage()
        {
            hits++;
            score = Mathf.Max(0, score - 10);
            immunityUntil = elapsed + 1.2f;
            captured = score <= 50;
            ReproducirEfecto(sonidoGolpe);
            Notify("Impacto · −10 puntos.");
        }

        private void Notify(string text)
        {
            notice = text;
            noticeUntil = elapsed + 3.5f;
        }

        private void ReproducirEfecto(AudioClip clip, float volumen = 1f)
        {
            if (audioSFX != null && clip != null)
                audioSFX.PlayOneShot(clip, volumen);
        }

        private void Respawn()
        {
            controller.enabled = false;
            transform.position = spawn;
            controller.enabled = true;
            verticalSpeed = -2f;
        }

        private void Restart()
        {
            spawn = spawnInicial;
            puntoActual = 0;
            Respawn();
            fuel = 10f;
            documentoObtenido = false;
            if (documento) documento.gameObject.SetActive(true);
            score = 100;
            hits = 0;
            elapsed = 0f;
            immunityUntil = 0f;
            boostUntil = 0f;
            noticeUntil = 0f;
            collected = paused = journal = controles = captured = completed = false;
            if (guard != null) guard.transform.position = guardOrigin;
            for (int i = 0; i < guardiasExtra.Length; i++)
                if (guardiasExtra[i] != null) guardiasExtra[i].transform.position = guardiasExtraOrigen[i];
            if (evidence != null) evidence.gameObject.SetActive(true);
            if (battery != null) battery.gameObject.SetActive(true);
            foreach (Collider extra in bateriasExtra)
                if (extra != null) extra.gameObject.SetActive(true);
        }

        private void ActualizarTunel()
        {
            if (hoja) MoverHoja(hoja, elapsed * velocidadTunel);
            if (vapor) MoverVapor(vapor, avisoVapor, elapsed * velocidadTunel);
            foreach (Compuerta c in compuertasExtra)
                if (c.hoja) MoverHoja(c.hoja, elapsed * velocidadTunel + c.desfase);
            foreach (Purga p in purgasExtra)
                if (p.vapor) MoverVapor(p.vapor, p.aviso, elapsed * velocidadTunel + p.desfase);
        }

        private void MoverHoja(Transform h, float tiempo)
        {
            float ciclo = Mathf.Repeat(tiempo, 6f);
            float altura = Mathf.Clamp01(Mathf.Min(ciclo - 1f, 5.4f - ciclo)) * 3.0f;
            h.localPosition = Vector3.up * altura;
        }

        private void MoverVapor(Transform v, Renderer aviso, float tiempo)
        {
            float fase = Mathf.Repeat(tiempo, 4.8f);
            v.gameObject.SetActive(fase >= 2.6f);
            if (aviso) aviso.enabled = fase >= 1.7f && (fase >= 2.6f || Mathf.Repeat(fase, .24f) < .15f);
            if (v.gameObject.activeSelf)
                v.localScale = new Vector3(1f, .93f + .07f * Mathf.Sin(tiempo * 13f), 1f);
        }

        private GUIStyle lectura, encabezado, boton;
        private int ultimaFuente;
        private void OnGUI()
        {
            if (prologo != null)
            {
                if (prologo.Dibujar())
                {
                    entradaDesdeComic = 1f;
                    TerminarHistoria();
                }
                return;
            }
            if (entradaDesdeComic > 0f)
            {
                PrologoCampana.DibujarOscuridad(entradaDesdeComic);
                return;
            }
            if (!controller) return;
            if (journal)
            {
                if (interfaz.Expediente(nivel, p => p.Categoria == NivelesFinales.CategoriaPrueba.Documentos ? documentoObtenido : collected, soloNivel: true, anfitrion: gameObject))
                    journal = false;
                return;
            }
            if (!SimulacionDetenida && !controles)
            {
                int total = documento ? 2 : 1;
                int recogidas = (collected ? 1 : 0) + (documento && documentoObtenido ? 1 : 0);
                string objetivo = elapsed < noticeUntil ? notice :
                    Requisitos ? "Dirígete a la extracción." :
                    documento && collected ? "Busca la guía de transporte." : Pruebas[nivel - 1];
                interfaz.Hud(nivel, fuel / 10f, RutaCampana.PuntuacionConTiempo(nivel, score, elapsed), hits, recogidas, total, objetivo, camaraHud,
                    controller.bounds.center, false);
                return;
            }

            if ((completed || captured) && !controles)
            {
                switch (interfaz.Resultado(nivel, RutaCampana.Titulo(nivel), score, hits, elapsed, avisoCarga,
                    captured ? "La organización te ha capturado tras recibir demasiados golpes." : null))
                {
                    case InterfazCampana.AccionResultado.Avanzar:
                        avisoCarga = !RutaCampana.Cargar(RutaCampana.Escena(nivel + 1));
                        break;
                    case InterfazCampana.AccionResultado.Menu:
                        avisoCarga = !RutaCampana.Cargar(RutaCampana.Menu);
                        break;
                    case InterfazCampana.AccionResultado.Reintentar:
                        avisoCarga = false;
                        Restart();
                        break;
                }
                return;
            }

            if (paused && !controles)
            {
                switch (interfaz.Pausa(RutaCampana.Titulo(nivel), avisoCarga))
                {
                    case InterfazCampana.AccionPausa.Continuar:
                        paused = false;
                        break;
                    case InterfazCampana.AccionPausa.Reiniciar:
                        avisoCarga = false;
                        Restart();
                        break;
                    case InterfazCampana.AccionPausa.Menu:
                        avisoCarga = !RutaCampana.Cargar(RutaCampana.Menu);
                        break;
                }
                return;
            }

            float unidad = Mathf.Clamp(Mathf.Min(Screen.width / 1100f, Screen.height / 660f), .68f, 2.8f);
            int fuente = Mathf.RoundToInt(19 * unidad);
            if (lectura == null || fuente != ultimaFuente)
            {
                ultimaFuente = fuente;
                lectura = new GUIStyle(GUI.skin.label) { fontSize = fuente, wordWrap = true };
                lectura.normal.textColor = Color.white;
                encabezado = new GUIStyle(lectura) { fontSize = Mathf.RoundToInt(26 * unidad), fontStyle = FontStyle.Bold };
                boton = new GUIStyle(GUI.skin.button) { fontSize = fuente };
            }
            float ancho = Mathf.Min(Screen.width - 24f, 620f * unidad);
            float alto = Mathf.Min(Screen.height - 24f, 420f * unidad);
            var area = new Rect((Screen.width - ancho) / 2f, (Screen.height - alto) / 2f, ancho, alto);
            InterfazCampana.Caja(area, InterfazCampana.Tinta);
            GUILayout.BeginArea(new Rect(area.x + 14f, area.y + 12f, area.width - 28f, area.height - 24f));
            GUILayout.Label("Controles", encabezado);
            GUILayout.Label("A / D o flechas · Moverse\nEspacio · Saltar\nShift · Propulsor\nE o F · Interactuar\nTab · Expediente\nEsc · Pausa", lectura);
            if (GUILayout.Button("Volver al juego", boton)) controles = false;
            GUILayout.EndArea();
        }
        private bool avisoCarga;
    }
}