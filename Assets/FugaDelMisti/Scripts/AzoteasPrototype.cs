using UnityEngine;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

namespace FugaDelMisti
{
    [RequireComponent(typeof(CharacterController))]
    public sealed class AzoteasPrototype : MonoBehaviour
    {
        [Range(1,3)] public int nivel = 1;
        public Collider documento;
        public Transform hoja;
        public Transform vapor;
        public Renderer avisoVapor;
        public Collider zonaVapor;
        public float limiteCamara = 29f;
        private bool documentoObtenido;
        private float combustibleEntrada;
        private static readonly string[] Titulos = { "Azoteas del Centro I", "Azoteas del Centro II", "Túneles del Sistema de Agua I" };
        private static readonly string[] Pruebas = { "PR-001 · Fotografía de residuos", "PR-002 · Fotografía del vertido", "PR-004 · Muestra de agua" };
        private static readonly string[] Detalles = { "Bolsas de residuos apiladas en una azotea.", "Una tubería descarga residuos hacia el canal.", "El frasco contiene agua del conducto afectado." };
        private const string Guia = "PR-003 · Guía de transporte";
        private string SaveKey => Clave(nivel);
        private static string Clave(int n) => n == 1 ? "FugaDelMisti.AzoteasI.Completed" : "FugaDelMisti.Nivel" + n + ".Completed";
        private bool Requisitos => collected && (documento == null || documentoObtenido);

        public Transform cameraRig;
        public Collider evidence;
        public Collider battery;
        public Collider extraction;
        public Collider guard;

        private CharacterController controller;
        private Vector3 spawn;
        private Vector3 guardOrigin;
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
            spawn = transform.position;
            guardOrigin = guard.transform.position;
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
            fuel = Mathf.Max(0f, fuel - 0.1f * dt);
            ActualizarTunel();
            guard.transform.position = guardOrigin + Vector3.right * (Mathf.Sin(elapsed * 1.65f) * 1.45f);

            if (controller.isGrounded && verticalSpeed < 0f)
                verticalSpeed = jumpPressed ? 8.7f : -2f;

            if (boostPressed && fuel >= 0.5f)
            {
                fuel -= 0.5f;
                verticalSpeed = 7.2f;
                boostUntil = elapsed + 0.32f;
            }

            verticalSpeed = Mathf.Max(-26f, verticalSpeed - 19f * dt);
            CollisionFlags collisions = controller.Move(new Vector3(direction * 6f, verticalSpeed, 0f) * dt);
            if ((collisions & CollisionFlags.Above) != 0)
                verticalSpeed = Mathf.Min(0f, verticalSpeed);

            if (transform.position.y < -5f)
            {
                ApplyDamage();
                if (!captured)
                    Respawn();
                return;
            }

            Bounds playerBounds = controller.bounds;
            if ((guard.gameObject.activeInHierarchy && guard.bounds.Intersects(playerBounds) || zonaVapor && vapor.gameObject.activeSelf && zonaVapor.bounds.Intersects(playerBounds)) && elapsed >= immunityUntil)
            {
                ApplyDamage();
                if (captured)
                    return;
            }

            if (battery.gameObject.activeSelf && battery.bounds.Intersects(playerBounds))
            {
                fuel = Mathf.Min(10f, fuel + 2f);
                battery.gameObject.SetActive(false);
                Notify("Batería recogida.");
            }

            if (!interact)
                return;

            if (!collected && evidence.bounds.Intersects(playerBounds))
            {
                collected = true;
                evidence.gameObject.SetActive(false);
                Notify("Prueba agregada al expediente.");
            }
            else if (documento && !documentoObtenido && documento.bounds.Intersects(playerBounds))
            {
                documentoObtenido = true;
                documento.gameObject.SetActive(false);
                Notify("Guía de transporte incorporada.");
            }
            else if (extraction.bounds.Intersects(playerBounds))
            {
                if (!Requisitos)
                {
                    Notify("Falta: " + (!collected ? Pruebas[nivel-1] : Guia));
                    return;
                }

                PlayerPrefs.SetFloat(SaveKey + ".fuel", fuel);
                PlayerPrefs.SetInt(SaveKey, 1);
                PlayerPrefs.Save();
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

        private void ApplyDamage()
        {
            hits++;
            score = Mathf.Max(0, score - 10);
            immunityUntil = elapsed + 1.2f;
            captured = score <= 50;
            Notify("Impacto · −10 puntos.");
        }

        private void Notify(string text)
        {
            notice = text;
            noticeUntil = elapsed + 3.5f;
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
            guard.transform.position = guardOrigin;
            evidence.gameObject.SetActive(true);
            battery.gameObject.SetActive(true);
        }

        private void ActualizarTunel()
        {
            if (!hoja) return;
            float ciclo = Mathf.Repeat(elapsed, 6f);
            float altura = Mathf.Clamp01(Mathf.Min(ciclo - 1f, 5.4f - ciclo)) * 3.0f;
            hoja.localPosition = Vector3.up * altura;
            float fase = Mathf.Repeat(elapsed, 4.8f);
            vapor.gameObject.SetActive(fase >= 2.6f);
            avisoVapor.enabled = fase >= 1.7f && (fase >= 2.6f || Mathf.Repeat(fase, .24f) < .15f);
            if (vapor.gameObject.activeSelf)
                vapor.localScale = new Vector3(1f, .93f + .07f * Mathf.Sin(elapsed * 13f), 1f);
        }

        private GUIStyle lectura, encabezado, boton;
        private int ultimaFuente;
        private void OnGUI()
        {
            if (!controller) return;
            float unidad = Mathf.Clamp(Mathf.Min(Screen.width / 1100f, Screen.height / 660f), .68f, 2.8f);
            int fuente = Mathf.RoundToInt(19 * unidad);
            if (lectura == null || fuente != ultimaFuente)
            {
                ultimaFuente = fuente;
                lectura = new GUIStyle(GUI.skin.label) { fontSize = fuente, wordWrap = true };
                lectura.normal.textColor = Color.white;
                encabezado = new GUIStyle(lectura) { fontSize = Mathf.RoundToInt(26 * unidad), fontStyle = FontStyle.Bold };
                boton = new GUIStyle(GUI.skin.button) {fontSize = fuente};
            }
            bool panel = SimulacionDetenida;
            float ancho = Mathf.Min(Screen.width - 16, (panel ? 650 : 526) * unidad);
            float alto = Mathf.Min(Screen.height - 12, (panel ? 465 : 182) * unidad);
            var area = new Rect(panel ? (Screen.width-ancho)/2 : 8, panel ? (Screen.height-alto)/2 : 8, ancho, alto);
            Color color = GUI.color;
            GUI.color = new Color(.055f,.095f,.12f,.96f);
            GUI.DrawTexture(area, Texture2D.whiteTexture);
            GUI.color = color;
            area.x += 12; area.y += 7; area.width -= 24; area.height -= 14;
            GUILayout.BeginArea(area);
            GUILayout.Label(journal ? "Expediente de denuncia" : Titulos[nivel - 1], encabezado);
            if (journal)
            {
                for (int n = 1; n <= nivel; n++)
                {
                    bool obtenido = n == nivel ? collected : PlayerPrefs.GetInt(Clave(n)) == 1;
                    GUILayout.Label((obtenido ? "✓ " : "Pendiente · ") + Pruebas[n-1], lectura);
                    if (obtenido) GUILayout.Label(Detalles[n-1], lectura);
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
                if (completed && nivel < 3 && GUILayout.Button("Siguiente nivel", boton))
                {
                    string siguiente = nivel == 1 ? "AzoteasCentroII" : "TunelesAguaI";
                    if (Application.CanStreamedLevelBeLoaded(siguiente))
                        UnityEngine.SceneManagement.SceneManager.LoadScene(siguiente);
                    else avisoCarga = true;
                }
                if (avisoCarga) GUILayout.Label("Genera las tres escenas desde el menú Fuga del Misti e inclúyelas en el perfil de compilación activo.", lectura);
                if (GUILayout.Button("Reintentar", boton)) { avisoCarga = false; Restart(); }
            }
            else
            {
                GUILayout.Label($"Combustible {fuel:0.0}/10   ·   Puntaje {score}%   ·   Pruebas {(collected ? 1 : 0)+(documentoObtenido ? 1 : 0)}/{(documento ? 2 : 1)}", lectura);
                GUILayout.Label(elapsed < noticeUntil ? notice : Requisitos ? "Alcanza la extracción y pulsa E." :
                    nivel == 3 ? "Toma la muestra. Observa la señal antes del vapor." :
                    nivel == 2 ? "Busca la foto del vertido y la guía de transporte." : "Busca la fotografía de residuos.", lectura);
                GUILayout.Label("A/D mover · Espacio saltar · Shift impulso · E tomar · Tab expediente · Esc pausa", lectura);
            }
            GUILayout.EndArea();
        }
        private bool avisoCarga;
    }
}
