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
        public Collider documento;
        public Transform hoja;
        public Transform vapor;
        public Renderer avisoVapor;
        public Collider zonaVapor;
        public float limiteCamara = 29f;
        private bool documentoObtenido;
        private float combustibleEntrada;

        private static readonly string[] Titulos =
        {
            "Azoteas del Centro I",
            "Azoteas del Centro II",
            "Túneles del Sistema de Agua I",
            "Azoteas del Centro III",
            "Túneles del Sistema de Agua II",
            "Del Centro al Chili",
            "Zona Industrial I",
            "Zona Industrial II",
            "Borde del Misti I"
        };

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

        private static readonly string[] Detalles =
        {
            "Bolsas de residuos apiladas en una azotea.",
            "Una tubería descarga residuos hacia el canal.",
            "El frasco contiene agua del conducto afectado.",
            "Contenedores sin etiqueta guardados en una azotea vigilada.",
            "El colector principal arrastra residuos hacia el río.",
            "El registro confirma el vertido hacia el río Chili.",
            "Registro operativo de descargas en la zona industrial.",
            "Archivo digital con rutas y operaciones de la planta.",
            "Evidencia fotográfica de residuos y daños en zona arqueológica."
        };

        private static readonly string[] Siguientes =
        {
            "AzoteasCentroII",
            "TunelesAguaI",
            "AzoteasCentroIII",
            "TunelesAguaII",
            "FugaFinalChili",
            "Nivel7",
            "Nivel8",
            "Nivel9",
            ""
        };

        private const string Guia = "PR-003 · Guía de transporte";
        private string SaveKey => Clave(nivel);
        private static string Clave(int n) => n == 1 ? "FugaDelMisti.AzoteasI.Completed" : "FugaDelMisti.Nivel" + n + ".Completed";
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
        public bool SimulacionDetenida => paused || journal || captured || completed;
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

            combustibleEntrada = nivel == 1 ? 10f : PlayerPrefs.GetFloat(Clave(nivel - 1) + ".fuel", 10f);
            Restart();
        }

        private void Update()
        {
#if ENABLE_INPUT_SYSTEM
            Keyboard keyboard = Keyboard.current;
            if (keyboard == null)
                return;

            bool pausePressed = keyboard.escapeKey.wasPressedThisFrame;
            bool journalPressed = keyboard.tabKey.wasPressedThisFrame;
            bool jumpPressed = keyboard.spaceKey.wasPressedThisFrame;
            bool boostPressed = keyboard.leftShiftKey.wasPressedThisFrame ||
                keyboard.rightShiftKey.wasPressedThisFrame;
            bool interact = keyboard.eKey.wasPressedThisFrame || keyboard.fKey.wasPressedThisFrame;
            float direction = Axis(keyboard.aKey.isPressed || keyboard.leftArrowKey.isPressed,
                keyboard.dKey.isPressed || keyboard.rightArrowKey.isPressed);
#elif ENABLE_LEGACY_INPUT_MANAGER
            bool pausePressed = Input.GetKeyDown(KeyCode.Escape);
            bool journalPressed = Input.GetKeyDown(KeyCode.Tab);
            bool jumpPressed = Input.GetKeyDown(KeyCode.Space);
            bool boostPressed = Input.GetKeyDown(KeyCode.LeftShift) || Input.GetKeyDown(KeyCode.RightShift);
            bool interact = Input.GetKeyDown(KeyCode.E) || Input.GetKeyDown(KeyCode.F);
            float direction = Axis(Input.GetKey(KeyCode.A) || Input.GetKey(KeyCode.LeftArrow),
                Input.GetKey(KeyCode.D) || Input.GetKey(KeyCode.RightArrow));
#else
            bool pausePressed = false, journalPressed = false, jumpPressed = false;
            bool boostPressed = false, interact = false;
            float direction = 0f;
#endif
            if (captured || completed)
                return;

            if (pausePressed)
            {
                if (journal)
                    journal = false;
                else
                    paused = !paused;
            }

            if (journalPressed && !paused)
                journal = !journal;

            if (paused || journal)
                return;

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
            fuel = combustibleEntrada;
            documentoObtenido = false;
            if (documento) documento.gameObject.SetActive(true);
            score = 100;
            hits = 0;
            elapsed = 0f;
            immunityUntil = 0f;
            boostUntil = 0f;
            noticeUntil = 0f;
            collected = paused = journal = captured = completed = false;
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
            if (!controller) return;
            int idx = Mathf.Clamp(nivel - 1, 0, Titulos.Length - 1);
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
            bool panel = SimulacionDetenida;
            float ancho = Mathf.Min(Screen.width - 16, (panel ? 650 : 526) * unidad);
            float alto = Mathf.Min(Screen.height - 12, (panel ? 465 : 182) * unidad);
            var area = new Rect(panel ? (Screen.width - ancho) / 2 : 8, panel ? (Screen.height - alto) / 2 : 8, ancho, alto);
            Color color = GUI.color;
            GUI.color = new Color(.055f, .095f, .12f, .96f);
            GUI.DrawTexture(area, Texture2D.whiteTexture);
            GUI.color = color;
            area.x += 12; area.y += 7; area.width -= 24; area.height -= 14;
            GUILayout.BeginArea(area);
            GUILayout.Label(journal ? "Expediente de denuncia" : Titulos[idx], encabezado);
            if (journal)
            {
                for (int n = 1; n <= nivel; n++)
                {
                    int k = Mathf.Clamp(n - 1, 0, Pruebas.Length - 1);
                    bool obtenido = n == nivel ? collected : PlayerPrefs.GetInt(Clave(n)) == 1;
                    GUILayout.Label((obtenido ? "✓ " : "Pendiente · ") + Pruebas[k], lectura);
                    if (obtenido) GUILayout.Label(Detalles[k], lectura);
                    if (n == 2)
                        GUILayout.Label(((nivel == 2 ? documentoObtenido : obtenido) ? "✓ " : "Pendiente · ") + Guia, lectura);
                }
                if (GUILayout.Button("Volver", boton)) journal = false;
            }
            else if (panel)
            {
                GUILayout.Label(completed ? "Extracción completada" : captured ? "Capturado" : "En pausa", lectura);
                GUILayout.Label($"Puntuación {score}%   ·   Golpes {hits}   ·   Tiempo {elapsed:0} s", lectura);
                if (paused && GUILayout.Button("Continuar", boton)) paused = false;
                if (completed && !string.IsNullOrEmpty(Siguientes[idx]) && GUILayout.Button("Siguiente nivel", boton))
                {
                    string siguiente = Siguientes[idx];
                    if (Application.CanStreamedLevelBeLoaded(siguiente))
                        UnityEngine.SceneManagement.SceneManager.LoadScene(siguiente);
                    else avisoCarga = true;
                }
                if (avisoCarga) GUILayout.Label("El siguiente nivel todavía no está disponible: falta agregar su escena al Build Settings.", lectura);
                if (GUILayout.Button("Reintentar", boton)) { avisoCarga = false; Restart(); }
            }
            else
            {
                GUILayout.Label($"Combustible {fuel:0.0}/10   ·   Puntaje {score}%   ·   Pruebas {(collected ? 1 : 0) + (documentoObtenido ? 1 : 0)}/{(documento ? 2 : 1)}", lectura);
                GUILayout.Label(elapsed < noticeUntil ? notice : Requisitos ? "Alcanza la extracción y pulsa E." :
                    nivel == 7 ? "Evita drones y maquinaria pesada; consigue el registro industrial." :
                    nivel == 6 ? "Cuida el combustible y busca los puntos de control." :
                    nivel == 5 ? "Las compuertas y el vapor van desfasados: cruza entre ciclos." :
                    nivel == 4 ? "Hay tres guardias. Busca la foto y la guía de transporte." :
                    nivel == 3 ? "Toma la muestra. Observa la señal antes del vapor." :
                    nivel == 2 ? "Busca la foto del vertido y la guía de transporte." : "Busca la fotografía de residuos.", lectura);
                GUILayout.Label("A/D mover · Espacio saltar · Shift impulso · E tomar · Tab expediente · Esc pausa", lectura);
            }
            GUILayout.EndArea();
        }
        private bool avisoCarga;
    }
}