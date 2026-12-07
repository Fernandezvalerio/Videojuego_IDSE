using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

namespace FugaDelMisti.NivelesFinales
{
    [RequireComponent(typeof(CharacterController))]
    public sealed class ControladorNivelFinal : MonoBehaviour
    {
        [Header("Configuración del nivel")]
        [Range(10, 12)] public int nivel = 10;
        public Transform cameraRig;
        public float camMinX = 6f;
        public float camMaxX = 72f;
        public float camMinY = 4.2f;
        public float camMaxY = 21f;
        public float camOffsetY = 2.6f;
        public float limiteCaida = -6f;

        [Header("Referencias de nivel")]
        public ColeccionableFinal extraccion;
        public ColeccionableFinal[] evidencias;
        public ColeccionableFinal[] baterias;
        public ColeccionableFinal[] checkpoints;
        public EnemigoFinal[] enemigos;
        public EnemigoFinal jefeNivel;
        public ObstaculoFinal[] obstaculos;
        public Transform efectoAtaque;

        // Propiedades públicas para VisualPersonajeFinal
        private const float CombustibleMaximo = 10f;
        private const float LimiteSinCombustible = 40f;
        private const float DuracionFundido = 2f;
        private int PorcentajeCombustible => Mathf.CeilToInt(fuel / CombustibleMaximo * 100f);

        public bool SimulacionDetenida => paused || journal || showControls || captured || completed || transmitiendo;
        public float VelocidadVertical => verticalSpeed;
        public bool ImpulsoActivo => elapsed < boostUntil;
        public bool Deslizando => elapsed < slideUntil;
        public bool Atacando => elapsed < attackVisualUntil;
        public bool InmuneActivo => elapsed < immunityUntil && !SimulacionDetenida;
        public int SentidoJugador { get; private set; } = 1;

        private CharacterController controller;
        private AudioSinteticoFinal audioSfx;
        private Vector3 spawnInicial;
        private Vector3 checkpointActual;
        private enum PasoTutorial { Ataque, Deslizamiento, Empuje, Terminado }

        private PasoTutorial tutorial;
        private float tiempoSinCombustible;
        private float fundidoCaptura;
        private bool capturaPorCombustible;
        private float fuel;
        private float verticalSpeed;
        private float elapsed;
        private float immunityUntil;
        private float boostUntil;
        private float slideUntil;
        private float attackCooldownUntil;
        private float attackVisualUntil;
        private float noticeUntil;
        private string notice;
        private int score;
        private int hits;
        private bool paused;
        private bool journal;
        private bool showControls;
        private bool showCredits;
        private bool captured;
        private bool completed;
        private bool transmitiendo;
        private float progresoTransmision;
        private bool avisoCarga;
        private bool enViento;
        private int categoriaFiltro = -1; // -1 = todas
        private Vector2 scrollExpediente;

        private readonly HashSet<string> recogidasEnNivel = new HashSet<string>();
        private readonly HashSet<EnemigoFinal> golpeadosEnAtaque = new HashSet<EnemigoFinal>();
        private ObstaculoFinal perseguidorRef;

        private void Awake()
        {
            controller = GetComponent<CharacterController>();
            audioSfx = GetComponent<AudioSinteticoFinal>();
            if (!audioSfx) audioSfx = gameObject.AddComponent<AudioSinteticoFinal>();
        }

        private void Start()
        {
            spawnInicial = transform.position;

            if (enemigos != null)
            {
                foreach (var e in enemigos)
                    if (e) e.AsignarAudio(audioSfx);
            }
            if (jefeNivel) jefeNivel.AsignarAudio(audioSfx);

            if (obstaculos != null)
            {
                foreach (var o in obstaculos)
                    if (o && o.tipo == TipoObstaculo.PerseguidorHuida)
                        perseguidorRef = o;
            }

            if (efectoAtaque) efectoAtaque.gameObject.SetActive(false);
            Restart();
        }

        private void Update()
        {
            LeerEntradas(out bool pausePressed, out bool journalPressed, out bool controlsPressed, out bool jumpPressed,
                out bool boostPressed, out bool slidePressed, out bool slideHeld,
                out bool attackPressed, out bool pushHeld, out bool interact, out float direction);

            if (transmitiendo)
            {
                progresoTransmision = Mathf.MoveTowards(progresoTransmision, 1f, Time.unscaledDeltaTime * 0.42f);
                if (progresoTransmision >= 1f)
                {
                    transmitiendo = false;
                    completed = true;
                    audioSfx.Reproducir(TipoSonidoFinal.Transmision, 1f);
                }
                return;
            }

            if (captured)
            {
                fundidoCaptura = Mathf.MoveTowards(fundidoCaptura, 1f, Time.unscaledDeltaTime / DuracionFundido);
                return;
            }

            if (completed)
                return;

            if (controlsPressed)
            {
                showControls = !showControls;
                journal = false;
                return;
            }

            if (pausePressed)
            {
                if (showControls) showControls = false;
                else if (journal) journal = false;
                else paused = !paused;
            }

            if (journalPressed && !paused && !showControls)
            {
                journal = !journal;
                if (journal) scrollExpediente = Vector2.zero;
                showControls = false;
            }

            if (paused || journal || showControls)
                return;

            float dt = Time.deltaTime;
            if (fuel <= 0f && AcumularTiempoSinCombustible(dt))
                return;

            elapsed += dt;
            fuel = Mathf.Max(0f, fuel - 0.1f * dt);

            if (Mathf.Abs(direction) > 0.1f)
                SentidoJugador = direction > 0f ? 1 : -1;

            // Actualizar obstáculos y enemigos
            if (obstaculos != null)
            {
                foreach (var o in obstaculos)
                    if (o) o.ActualizarObstaculo(dt, elapsed, transform);
            }

            if (enemigos != null)
            {
                foreach (var e in enemigos)
                    if (e && e.Vivo) e.ActualizarEnemigo(dt, elapsed, transform);
            }

            // Deslizamiento (Ctrl / C)
            if ((slidePressed || (slideHeld && !Deslizando && controller.isGrounded && Mathf.Abs(direction) > 0.1f))
                && controller.isGrounded && !Deslizando)
            {
                slideUntil = elapsed + 0.52f;
                AjustarColliderDeslizamiento(true);
                if (tutorial == PasoTutorial.Deslizamiento)
                    tutorial = PasoTutorial.Empuje;
            }
            else if (Deslizando)
            {
                if (slideHeld && elapsed > slideUntil - 0.1f && elapsed < slideUntil + 0.3f)
                    slideUntil = Mathf.Max(slideUntil, elapsed + 0.05f);
            }
            else if (controller.height < 1.5f)
            {
                if (PuedeLevantarse())
                    AjustarColliderDeslizamiento(false);
                else
                    slideUntil = elapsed + 0.08f; // Mantener agachado bajo obstáculo bajo
            }

            // Ataque rápido (J)
            if (attackPressed && elapsed >= attackCooldownUntil && !Deslizando)
            {
                attackCooldownUntil = elapsed + 0.38f;
                attackVisualUntil = elapsed + 0.20f;
                golpeadosEnAtaque.Clear();
                audioSfx.Reproducir(TipoSonidoFinal.Ataque, 0.9f);
                if (efectoAtaque)
                {
                    efectoAtaque.localPosition = new Vector3(SentidoJugador * 1.05f, 0.92f, 0f);
                    efectoAtaque.localRotation = Quaternion.Euler(0f, SentidoJugador > 0 ? 0f : 180f, 0f);
                    efectoAtaque.gameObject.SetActive(true);
                }
                EjecutarGolpe();
                if (tutorial == PasoTutorial.Ataque)
                    tutorial = PasoTutorial.Deslizamiento;
            }
            else if (elapsed >= attackVisualUntil && efectoAtaque && efectoAtaque.gameObject.activeSelf)
            {
                efectoAtaque.gameObject.SetActive(false);
            }

            // Empujar caja (K)
            bool empujando = false;
            if (pushHeld && controller.isGrounded && Mathf.Abs(direction) > 0.1f && obstaculos != null)
            {
                foreach (var o in obstaculos)
                {
                    if (!o || o.tipo != TipoObstaculo.ObjetoEmpujable) continue;
                    float dx = o.transform.position.x - transform.position.x;
                    float dy = Mathf.Abs(o.transform.position.y - (transform.position.y + 0.6f));
                    if (Mathf.Abs(dx) <= 1.38f && dy <= 1.05f && Mathf.Sign(dx) == Mathf.Sign(direction))
                    {
                        if (o.IntentarEmpujar(direction, dt, 3.2f))
                        {
                            empujando = true;
                            if (tutorial == PasoTutorial.Empuje)
                                tutorial = PasoTutorial.Terminado;
                        }
                    }
                }
            }

            // Viento fuerte
            Bounds playerBoundsPre = controller.bounds;
            float vientoX = 0f;
            enViento = false;
            if (obstaculos != null)
            {
                foreach (var o in obstaculos)
                {
                    if (o && o.AfectaViento(playerBoundsPre, out float emp))
                    {
                        vientoX += emp;
                        enViento = true;
                    }
                }
            }

            // Salto y Propulsor (idéntico a AzoteasPrototype)
            if (controller.isGrounded && verticalSpeed < 0f)
            {
                if (jumpPressed && !Deslizando)
                {
                    verticalSpeed = 8.7f;
                    audioSfx.Reproducir(TipoSonidoFinal.Salto, 0.9f);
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
                if (controller.height < 1.5f && PuedeLevantarse())
                    AjustarColliderDeslizamiento(false);
                audioSfx.Reproducir(TipoSonidoFinal.Propulsor, 0.95f);
            }

            verticalSpeed = Mathf.Max(-26f, verticalSpeed - 19f * dt);

            float velX = Deslizando
                ? SentidoJugador * 7.4f
                : empujando
                    ? direction * 3.2f
                    : direction * 6f;

            velX += vientoX;

            CollisionFlags collisions = controller.Move(new Vector3(velX, verticalSpeed, 0f) * dt);
            if ((collisions & CollisionFlags.Above) != 0)
                verticalSpeed = Mathf.Min(0f, verticalSpeed);

            // Caída fuera del escenario
            if (transform.position.y < limiteCaida)
            {
                ApplyDamage();
                if (!captured)
                    Respawn();
                return;
            }

            Bounds playerBounds = controller.bounds;

            // Checkpoints
            if (checkpoints != null)
            {
                foreach (var cp in checkpoints)
                {
                    if (cp && !cp.recogido && cp.colisionador && cp.colisionador.bounds.Intersects(playerBounds))
                    {
                        cp.ActivarCheckpoint();
                        checkpointActual = cp.transform.position + Vector3.up * 0.1f;
                        Notify("Punto de control activado.");
                    }
                }
            }

            // Daño por enemigos, ondas sísmicas y obstáculos
            if (elapsed >= immunityUntil)
            {
                bool impacto = false;
                bool porPerseguidor = false;

                if (enemigos != null)
                {
                    foreach (var e in enemigos)
                    {
                        if (!e || !e.Vivo || !e.colisionador) continue;
                        if (e.colisionador.bounds.Intersects(playerBounds) || e.OndaSismicaDanina(playerBounds))
                        {
                            impacto = true;
                            break;
                        }
                    }
                }

                if (!impacto && obstaculos != null)
                {
                    foreach (var o in obstaculos)
                    {
                        if (o && o.CausaDanio(playerBounds))
                        {
                            impacto = true;
                            if (o.tipo == TipoObstaculo.PerseguidorHuida)
                                porPerseguidor = true;
                            break;
                        }
                    }
                }

                if (impacto)
                {
                    ApplyDamage();
                    if (captured) return;
                    if (porPerseguidor)
                        controller.Move(new Vector3(2.3f, 0.35f, 0f));
                }
            }

            // Baterías (+2 combustible)
            if (baterias != null)
            {
                foreach (var bat in baterias)
                {
                    if (bat && !bat.recogido && bat.colisionador && bat.colisionador.bounds.Intersects(playerBounds))
                    {
                        fuel = Mathf.Min(CombustibleMaximo, fuel + 2f);
                        tiempoSinCombustible = 0f;
                        bat.MarcarRecogido(true);
                        audioSfx.Reproducir(TipoSonidoFinal.Bateria, 1f);
                        Notify("Batería recogida · +2 combustible.");
                    }
                }
            }

            // Actualizar visuales de coleccionables y extracción
            bool jefeVivo = jefeNivel != null && jefeNivel.Vivo;
            if (evidencias != null)
            {
                foreach (var ev in evidencias)
                    if (ev && !ev.recogido) ev.ActualizarVisual(elapsed, true);
            }
            if (baterias != null)
            {
                foreach (var bat in baterias)
                    if (bat && !bat.recogido) bat.ActualizarVisual(elapsed, true);
            }
            if (extraccion)
            {
                extraccion.bloqueadoPorJefe = jefeVivo;
                extraccion.ActualizarVisual(elapsed, !jefeVivo && TodasPruebasNivelRecogidas());
            }

            // Recoger evidencias (E / F)
            if (interact && evidencias != null)
            {
                foreach (var ev in evidencias)
                {
                    if (ev && !ev.recogido && ev.colisionador && ev.colisionador.bounds.Intersects(playerBounds))
                    {
                        ev.MarcarRecogido(true);
                        recogidasEnNivel.Add(ev.pruebaId);
                        audioSfx.Reproducir(TipoSonidoFinal.Prueba, 1f);
                        Notify(nivel == 11 && !jefeVivo && TodasPruebasNivelRecogidas()
                            ? "Archivo guardado. Cruza la salida iluminada."
                            : "Prueba agregada al expediente.");
                        break;
                    }
                }
            }

            // La Huida I también activa la extracción al cruzar su salida.
            if ((interact || nivel == 11) && extraccion && extraccion.colisionador &&
                extraccion.colisionador.bounds.Intersects(playerBounds))
            {
                if (jefeVivo)
                {
                    if (interact)
                        Notify("Derrota primero al Líder para habilitar la extracción.");
                    return;
                }

                string faltante = ObtenerPrimeraPruebaFaltante();
                if (!string.IsNullOrEmpty(faltante))
                {
                    if (interact)
                        Notify("Falta: " + faltante);
                    return;
                }

                foreach (string id in recogidasEnNivel)
                    DatosExpedienteFinal.ConfirmarPrueba(id);

                PlayerPrefs.SetFloat(DatosExpedienteFinal.ClaveCombustible(nivel), fuel);
                PlayerPrefs.SetInt(DatosExpedienteFinal.ClaveNivelCompletado(nivel), 1);
                PlayerPrefs.Save();
                audioSfx.Reproducir(TipoSonidoFinal.Extraccion, 1f);

                if (nivel == 12)
                {
                    transmitiendo = true;
                    progresoTransmision = 0f;
                }
                else
                {
                    completed = true;
                }
            }
        }

        private void LateUpdate()
        {
            if (!cameraRig)
                return;

            float targetX = Mathf.Clamp(transform.position.x + 2.6f, camMinX, camMaxX);
            float targetY = Mathf.Clamp(transform.position.y + camOffsetY, camMinY, camMaxY);
            Vector3 target = new Vector3(targetX, targetY, -16f);
            cameraRig.position = Vector3.Lerp(cameraRig.position, target, 1f - Mathf.Exp(-6f * Time.unscaledDeltaTime));
        }

        private void EjecutarGolpe()
        {
            if (enemigos == null) return;
            Vector3 centroJugador = transform.position + Vector3.up * 0.8f;

            foreach (var e in enemigos)
            {
                if (!e || !e.Vivo || golpeadosEnAtaque.Contains(e)) continue;
                Vector3 posE = e.colisionador ? e.colisionador.bounds.center : e.transform.position;
                float dx = posE.x - centroJugador.x;
                float dy = Mathf.Abs(posE.y - centroJugador.y);
                bool delante = (SentidoJugador > 0 && dx >= -0.45f && dx <= 2.15f)
                            || (SentidoJugador < 0 && dx <= 0.45f && dx >= -2.15f);

                if (delante && dy <= 1.65f)
                {
                    golpeadosEnAtaque.Add(e);
                    bool derrotado = e.RecibirGolpe(1, SentidoJugador);
                    if (derrotado)
                    {
                        score = Mathf.Min(100, score + 5);
                        Notify(e.esJefe
                            ? "¡Líder derrotado! · +5 puntos."
                            : e.nombreEnemigo + " neutralizado · +5 puntos.");
                    }
                    else if (e.esJefe)
                    {
                        Notify($"Impacto al Líder · Vida restante: {e.VidaActual}/{e.vidaMaxima}");
                    }
                }
            }
        }

        private void AjustarColliderDeslizamiento(bool agachado)
        {
            if (agachado)
            {
                controller.height = 0.76f;
                controller.center = new Vector3(0f, 0.38f, 0f);
            }
            else
            {
                controller.height = 1.58f;
                controller.center = new Vector3(0f, 0.79f, 0f);
            }
        }

        private bool PuedeLevantarse()
        {
            Vector3 puntoSuperior = transform.position + Vector3.up * 1.24f;
            Collider[] hitsCol = Physics.OverlapSphere(puntoSuperior, 0.27f, Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore);
            foreach (var c in hitsCol)
            {
                if (c && c != controller && !c.transform.IsChildOf(transform))
                    return false;
            }
            return true;
        }

        private bool AcumularTiempoSinCombustible(float delta)
        {
            tiempoSinCombustible = Mathf.Min(tiempoSinCombustible + delta, LimiteSinCombustible);
            if (tiempoSinCombustible < LimiteSinCombustible)
                return false;

            capturaPorCombustible = captured = true;
            audioSfx.Reproducir(TipoSonidoFinal.Impacto, 1f);
            return true;
        }

        private void ApplyDamage()
        {
            hits++;
            score = Mathf.Max(0, score - 10);
            immunityUntil = elapsed + 1.2f;
            captured = score <= 50;
            audioSfx.Reproducir(TipoSonidoFinal.Impacto, 1f);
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
            transform.position = checkpointActual;
            AjustarColliderDeslizamiento(false);
            controller.enabled = true;
            verticalSpeed = -2f;
        }

        public void Restart()
        {
            checkpointActual = spawnInicial;
            Respawn();
            fuel = CombustibleMaximo;
            tiempoSinCombustible = fundidoCaptura = 0f;
            capturaPorCombustible = false;
            tutorial = nivel == 10 ? PasoTutorial.Ataque : PasoTutorial.Terminado;
            score = 100;
            hits = 0;
            elapsed = 0f;
            immunityUntil = 0f;
            boostUntil = 0f;
            slideUntil = 0f;
            attackCooldownUntil = 0f;
            attackVisualUntil = 0f;
            noticeUntil = 0f;
            enViento = false;
            paused = journal = showControls = showCredits = captured = completed = transmitiendo = avisoCarga = false;
            progresoTransmision = 0f;
            recogidasEnNivel.Clear();

            if (evidencias != null)
                foreach (var ev in evidencias)
                    if (ev) ev.MarcarRecogido(false);

            if (baterias != null)
                foreach (var bat in baterias)
                    if (bat) bat.MarcarRecogido(false);

            if (checkpoints != null)
                foreach (var cp in checkpoints)
                    if (cp) cp.ReiniciarCheckpoint();

            if (enemigos != null)
                foreach (var e in enemigos)
                    if (e) e.ReiniciarEstado();

            if (obstaculos != null)
                foreach (var o in obstaculos)
                    if (o) o.ReiniciarObstaculo();

            if (efectoAtaque) efectoAtaque.gameObject.SetActive(false);
        }

        private bool TodasPruebasNivelRecogidas()
        {
            var req = DatosExpedienteFinal.PruebasDeNivel(nivel);
            foreach (var p in req)
            {
                if (p.Obligatoria && !recogidasEnNivel.Contains(p.Id))
                    return false;
            }
            return true;
        }

        private string ObtenerPrimeraPruebaFaltante()
        {
            var req = DatosExpedienteFinal.PruebasDeNivel(nivel);
            foreach (var p in req)
            {
                if (p.Obligatoria && !recogidasEnNivel.Contains(p.Id))
                    return $"{p.Id} · {p.Nombre}";
            }
            return string.Empty;
        }

        private bool PruebaVisibleObtenida(DefinicionPrueba p)
        {
            if (p.Nivel == nivel)
                return recogidasEnNivel.Contains(p.Id);
            return DatosExpedienteFinal.EstaPruebaConfirmada(p);
        }

        private static float Axis(bool left, bool right) => (right ? 1f : 0f) - (left ? 1f : 0f);

        private void LeerEntradas(out bool pausePressed, out bool journalPressed, out bool controlsPressed, out bool jumpPressed,
            out bool boostPressed, out bool slidePressed, out bool slideHeld,
            out bool attackPressed, out bool pushHeld, out bool interact, out float direction)
        {
#if ENABLE_INPUT_SYSTEM
            Keyboard keyboard = Keyboard.current;
            if (keyboard == null)
            {
                pausePressed = journalPressed = controlsPressed = jumpPressed = boostPressed = slidePressed = slideHeld = attackPressed = pushHeld = interact = false;
                direction = 0f;
                return;
            }
            pausePressed = keyboard.escapeKey.wasPressedThisFrame;
            journalPressed = keyboard.tabKey.wasPressedThisFrame;
            controlsPressed = keyboard.mKey.wasPressedThisFrame;
            jumpPressed = keyboard.spaceKey.wasPressedThisFrame;
            boostPressed = keyboard.leftShiftKey.wasPressedThisFrame || keyboard.rightShiftKey.wasPressedThisFrame;
            slidePressed = keyboard.cKey.wasPressedThisFrame || keyboard.leftCtrlKey.wasPressedThisFrame || keyboard.rightCtrlKey.wasPressedThisFrame;
            slideHeld = keyboard.cKey.isPressed || keyboard.leftCtrlKey.isPressed || keyboard.rightCtrlKey.isPressed;
            attackPressed = keyboard.jKey.wasPressedThisFrame;
            pushHeld = keyboard.kKey.isPressed;
            interact = keyboard.eKey.wasPressedThisFrame || keyboard.fKey.wasPressedThisFrame;
            direction = Axis(keyboard.aKey.isPressed || keyboard.leftArrowKey.isPressed,
                keyboard.dKey.isPressed || keyboard.rightArrowKey.isPressed);
#elif ENABLE_LEGACY_INPUT_MANAGER
            pausePressed = Input.GetKeyDown(KeyCode.Escape);
            journalPressed = Input.GetKeyDown(KeyCode.Tab);
            controlsPressed = Input.GetKeyDown(KeyCode.M);
            jumpPressed = Input.GetKeyDown(KeyCode.Space);
            boostPressed = Input.GetKeyDown(KeyCode.LeftShift) || Input.GetKeyDown(KeyCode.RightShift);
            slidePressed = Input.GetKeyDown(KeyCode.C) || Input.GetKeyDown(KeyCode.LeftControl) || Input.GetKeyDown(KeyCode.RightControl);
            slideHeld = Input.GetKey(KeyCode.C) || Input.GetKey(KeyCode.LeftControl) || Input.GetKey(KeyCode.RightControl);
            attackPressed = Input.GetKeyDown(KeyCode.J);
            pushHeld = Input.GetKey(KeyCode.K);
            interact = Input.GetKeyDown(KeyCode.E) || Input.GetKeyDown(KeyCode.F);
            direction = Axis(Input.GetKey(KeyCode.A) || Input.GetKey(KeyCode.LeftArrow),
                Input.GetKey(KeyCode.D) || Input.GetKey(KeyCode.RightArrow));
#else
            pausePressed = journalPressed = controlsPressed = jumpPressed = boostPressed = slidePressed = slideHeld = attackPressed = pushHeld = interact = false;
            direction = 0f;
#endif
        }

        // =================== INTERFAZ DE USUARIO (HUD, EXPEDIENTE, PAUSA, FINAL) ===================
        private GUIStyle lectura, lecturaPequena, encabezado, boton, etiquetaAcento;
        private int ultimaFuente;

        private void OnGUI()
        {
            if (!controller) return;
            float unidad = Mathf.Clamp(Mathf.Min(Screen.width / 1100f, Screen.height / 660f), 0.68f, 2.5f);
            int fuente = Mathf.RoundToInt(18 * unidad);
            if (lectura == null || fuente != ultimaFuente)
            {
                ultimaFuente = fuente;
                lectura = new GUIStyle(GUI.skin.label) { fontSize = fuente, wordWrap = true };
                lectura.normal.textColor = Color.white;
                lecturaPequena = new GUIStyle(lectura) { fontSize = Mathf.RoundToInt(14 * unidad) };
                lecturaPequena.normal.textColor = new Color(0.84f, 0.89f, 0.92f);
                encabezado = new GUIStyle(lectura) { fontSize = Mathf.RoundToInt(24 * unidad), fontStyle = FontStyle.Bold };
                etiquetaAcento = new GUIStyle(lectura) { fontStyle = FontStyle.Bold };
                etiquetaAcento.normal.textColor = new Color(1f, 0.80f, 0.25f);
                boton = new GUIStyle(GUI.skin.button) { fontSize = fuente };
            }

            if (capturaPorCombustible)
            {
                DibujarCapturaPorCombustible(unidad);
                return;
            }

            if (transmitiendo)
            {
                DibujarTransmision(unidad);
                return;
            }

            if (!SimulacionDetenida)
            {
                DibujarHud(unidad);
                DibujarAvisoCombustible(unidad);
                DibujarTutorial(unidad);
                return;
            }

            float ancho = Mathf.Min(Screen.width - 20f, (journal ? 760f : 680f) * unidad);
            float alto = Mathf.Min(Screen.height - 20f, (journal ? 540f : 500f) * unidad);
            var area = new Rect((Screen.width - ancho) / 2f, (Screen.height - alto) / 2f, ancho, alto);
            PintarRectangulo(area, new Color(0.055f, 0.095f, 0.12f, 0.95f));

            GUILayout.BeginArea(new Rect(area.x + 14f, area.y + 10f, area.width - 28f, area.height - 20f));
            if (journal)
                DibujarExpediente(unidad);
            else
                DibujarPanelEstado(unidad);
            GUILayout.EndArea();
        }

        private static void PintarRectangulo(Rect area, Color color)
        {
            Color anterior = GUI.color;
            GUI.color = color;
            GUI.DrawTexture(area, Texture2D.whiteTexture);
            GUI.color = anterior;
        }

        private void DibujarHud(float unidad)
        {
            float margen = 10f * unidad;
            float ancho = Mathf.Min(Screen.width - margen * 2f, 312f * unidad);
            if (fuel <= 0f)
                ancho = Mathf.Min(ancho, (Screen.width - margen * 3f) * 0.5f);
            float anchoTexto = ancho - margen * 2f;

            int totalNivel = evidencias != null ? evidencias.Length : DatosExpedienteFinal.PruebasDeNivel(nivel).Count;
            var titulo = new GUIContent(DatosExpedienteFinal.TituloNivel(nivel));
            var estado = new GUIContent(EstadoHud());
            var puntaje = new GUIContent($"Puntaje {score}%   ·   Golpes {hits}/5");
            var recursos = new GUIContent($"Combustible {PorcentajeCombustible}%   ·   Pruebas {recogidasEnNivel.Count}/{totalNivel}");
            float altura = etiquetaAcento.CalcHeight(titulo, anchoTexto) + lecturaPequena.CalcHeight(recursos, anchoTexto) +
                lecturaPequena.CalcHeight(puntaje, anchoTexto) + lecturaPequena.CalcHeight(estado, anchoTexto) + 27f * unidad;
            var area = new Rect(margen, margen, ancho, altura);
            if (cameraRig && cameraRig.TryGetComponent(out Camera camara))
            {
                Vector3 punto = camara.WorldToViewportPoint(controller.bounds.center);
                var jugador = new Vector2(punto.x * Screen.width, (1f - punto.y) * Screen.height);
                if (new Rect(0f, 0f, area.xMax + 40f * unidad, area.yMax + 48f * unidad).Contains(jugador))
                {
                    if (fuel > 0f)
                        area.x = Screen.width - ancho - margen;
                    else
                        area.y = Screen.height - altura - margen - (tutorial == PasoTutorial.Terminado ? 0f : 120f * unidad);
                }
            }

            PintarRectangulo(area, new Color(0.035f, 0.07f, 0.09f, 0.62f));
            float y = area.y + 6f * unidad;
            float x = area.x + margen;
            y = DibujarLinea(titulo, etiquetaAcento, x, y, anchoTexto);
            y = DibujarLinea(recursos, lecturaPequena, x, y, anchoTexto);
            var barra = new Rect(x, y + 3f * unidad, anchoTexto, 4f * unidad);
            PintarRectangulo(barra, new Color(0.25f, 0.3f, 0.33f, 0.7f));
            barra.width *= Mathf.Clamp01(fuel / CombustibleMaximo);
            PintarRectangulo(barra, fuel < 1.5f ? new Color(0.95f, 0.35f, 0.2f) : new Color(0.18f, 0.72f, 0.96f));
            y = DibujarLinea(puntaje, lecturaPequena, x, y + 9f * unidad, anchoTexto);
            DibujarLinea(estado, lecturaPequena, x, y, anchoTexto);
        }

        private static float DibujarLinea(GUIContent texto, GUIStyle estilo, float x, float y, float ancho)
        {
            float alto = estilo.CalcHeight(texto, ancho);
            GUI.Label(new Rect(x, y, ancho, alto), texto, estilo);
            return y + alto;
        }

        private void DibujarAvisoCombustible(float unidad)
        {
            if (fuel > 0f) return;

            int segundos = Mathf.CeilToInt(LimiteSinCombustible - tiempoSinCombustible);
            var titulo = new GUIContent($"Sin combustible · 00:{segundos:00}");
            var aviso = new GUIContent("Sigue en movimiento. Recarga o llega a la salida antes de que te encuentre la organización.");
            float margen = 10f * unidad;
            float ancho = Mathf.Min(300f * unidad, (Screen.width - margen * 3f) * 0.5f);
            float anchoTexto = ancho - margen * 2f;
            var area = new Rect(Screen.width - ancho - margen, margen, ancho,
                etiquetaAcento.CalcHeight(titulo, anchoTexto) + lecturaPequena.CalcHeight(aviso, anchoTexto) + 16f * unidad);
            PintarRectangulo(area, new Color(0.19f, 0.075f, 0.04f, 0.87f));
            float y = DibujarLinea(titulo, etiquetaAcento, area.x + margen, area.y + 8f * unidad, anchoTexto);
            DibujarLinea(aviso, lecturaPequena, area.x + margen, y, anchoTexto);
        }

        private string EstadoHud()
        {
            if (elapsed < noticeUntil)
                return notice;
            if (jefeNivel && jefeNivel.Vivo && jefeNivel.EnCombateActivo)
                return $"Líder {jefeNivel.VidaActual}/{jefeNivel.vidaMaxima} · {jefeNivel.EstadoJefeTexto}";
            if (perseguidorRef && perseguidorRef.persecucionActiva && !perseguidorRef.persecucionTerminada)
                return $"Persecución · {Mathf.Max(0f, transform.position.x - perseguidorRef.transform.position.x):0.0} m";
            if (enViento)
                return "Viento fuerte · Busca cobertura.";
            if (jefeNivel && jefeNivel.Vivo)
                return "Derrota al Líder.";
            if (!TodasPruebasNivelRecogidas()) return "Reúne las pruebas del sector.";
            return nivel == 11 ? "Cruza la salida iluminada." : "Dirígete a la extracción.";
        }

        private void DibujarTutorial(float unidad)
        {
            string accion;
            string dialogo;
            switch (tutorial)
            {
                case PasoTutorial.Ataque:
                    accion = "J · Ataque rápido";
                    dialogo = "Mensajero: Un golpe rápido me servirá para apartar a los guardias.";
                    break;
                case PasoTutorial.Deslizamiento:
                    accion = "Ctrl · Deslizarse";
                    dialogo = "Mensajero: Si me deslizo, podré pasar por debajo de las vigas.";
                    break;
                case PasoTutorial.Empuje:
                    accion = "Mantén K y avanza hacia la caja";
                    dialogo = "Mensajero: Puedo acercar la caja al desnivel y usarla como escalón.";
                    break;
                default:
                    return;
            }

            float ancho = Mathf.Min(Screen.width - 24f, 420f * unidad);
            float anchoTexto = ancho - 24f * unidad;
            var accionTexto = new GUIContent(accion);
            var dialogoTexto = new GUIContent(dialogo);
            float alto = etiquetaAcento.CalcHeight(accionTexto, anchoTexto) + lecturaPequena.CalcHeight(dialogoTexto, anchoTexto) + 42f * unidad;
            var area = new Rect((Screen.width - ancho) * 0.5f, Screen.height - alto - 12f * unidad, ancho, alto);
            PintarRectangulo(area, new Color(0.035f, 0.07f, 0.09f, 0.82f));
            float x = area.x + 12f * unidad;
            float y = DibujarLinea(accionTexto, etiquetaAcento, x, area.y + 7f * unidad, anchoTexto);
            y = DibujarLinea(dialogoTexto, lecturaPequena, x, y, anchoTexto);
            if (GUI.Button(new Rect(x, y + 4f * unidad, anchoTexto, 24f * unidad), "Omitir práctica", boton))
                tutorial = PasoTutorial.Terminado;
        }

        private void DibujarCapturaPorCombustible(float unidad)
        {
            PintarRectangulo(new Rect(0f, 0f, Screen.width, Screen.height), new Color(0f, 0f, 0f, fundidoCaptura));
            if (fundidoCaptura < 1f)
                return;

            float ancho = Mathf.Min(Screen.width - 24f, 470f * unidad);
            float alto = 140f * unidad;
            GUILayout.BeginArea(new Rect((Screen.width - ancho) * 0.5f, (Screen.height - alto) * 0.5f, ancho, alto));
            GUILayout.Label("La organización te ha capturado", encabezado);
            GUILayout.Label("No te quedes mucho tiempo en el mismo lugar.", lectura);
            if (GUILayout.Button("Reiniciar nivel", boton))
                Restart();
            GUILayout.EndArea();
        }

        private static readonly string[] CategoriasExpediente =
        {
            "Todas", DatosExpedienteFinal.NombreCategoria((CategoriaPrueba)0),
            DatosExpedienteFinal.NombreCategoria((CategoriaPrueba)1), DatosExpedienteFinal.NombreCategoria((CategoriaPrueba)2),
            DatosExpedienteFinal.NombreCategoria((CategoriaPrueba)3), DatosExpedienteFinal.NombreCategoria((CategoriaPrueba)4)
        };

        private void DibujarExpediente(float unidad)
        {
            GUILayout.Label("Expediente de denuncia", encabezado);
            scrollExpediente = GUILayout.BeginScrollView(scrollExpediente, GUILayout.ExpandHeight(true));

            GUILayout.Label("Evidencias de este nivel", etiquetaAcento);
            foreach (var prueba in DatosExpedienteFinal.PruebasDeNivel(nivel))
            {
                bool ok = PruebaVisibleObtenida(prueba);
                GUILayout.Label($"{prueba.Id} · {prueba.Nombre}", ok ? etiquetaAcento : lectura);
                GUILayout.Label(ok ? "Recogida" : prueba.Obligatoria ? "Pendiente · necesaria para extraer" : "Pendiente · opcional", lecturaPequena);
            }
            if (jefeNivel)
                GUILayout.Label(jefeNivel.Vivo ? "Salida bloqueada hasta derrotar al Líder." : "Líder derrotado.", lecturaPequena);

            GUILayout.Space(10f * unidad);
            GUILayout.Label("Expediente general", etiquetaAcento);
            int obtenidas = 0;
            foreach (var p in DatosExpedienteFinal.TodasLasPruebas)
                if (PruebaVisibleObtenida(p)) obtenidas++;

            string estadoExp = obtenidas == DatosExpedienteFinal.TodasLasPruebas.Length
                ? "Expediente completo y listo para denuncia"
                : "Expediente en curso";
            GUILayout.Label($"Pruebas reunidas: {obtenidas}/{DatosExpedienteFinal.TodasLasPruebas.Length}   ·   {estadoExp}", lectura);

            categoriaFiltro = GUILayout.SelectionGrid(categoriaFiltro + 1, CategoriasExpediente, Screen.width < 650 ? 2 : 3, boton) - 1;
            foreach (var p in DatosExpedienteFinal.TodasLasPruebas)
            {
                if (categoriaFiltro >= 0 && (int)p.Categoria != categoriaFiltro) continue;
                bool ok = PruebaVisibleObtenida(p);
                GUILayout.Label($"{(ok ? "✓" : "○")} [{p.Id}] {p.Nombre}  (Nivel {p.Nivel} · {p.Tipo})", ok ? etiquetaAcento : lectura);
                GUILayout.Label(ok ? p.Descripcion : "Pendiente por recolectar en el recorrido.", lecturaPequena);
                GUILayout.Space(4f);
            }
            GUILayout.EndScrollView();

            if (GUILayout.Button("Volver (Tab / Esc)", boton)) journal = false;
        }

        private void DibujarTransmision(float unidad)
        {
            float ancho = Mathf.Min(Screen.width - 24f, 660f * unidad);
            float alto = Mathf.Min(Screen.height - 24f, 240f * unidad);
            var area = new Rect((Screen.width - ancho) / 2f, (Screen.height - alto) / 2f, ancho, alto);
            Color prev = GUI.color;
            GUI.color = new Color(0.055f, 0.095f, 0.12f, 0.97f);
            GUI.DrawTexture(area, Texture2D.whiteTexture);
            GUI.color = prev;

            GUILayout.BeginArea(new Rect(area.x + 18f, area.y + 16f, area.width - 36f, area.height - 32f));
            GUILayout.Label("TRANSMISIÓN DEL EXPEDIENTE DE DENUNCIA", encabezado);
            GUILayout.Space(8f);
            GUILayout.Label("Enviando evidencias fotográficas, muestras, documentos y archivo maestro de Los Corruptores del Misti...", lectura);
            GUILayout.Space(12f);
            Rect bar = GUILayoutUtility.GetRect(10f, 20f * unidad);
            GUI.color = new Color(0.2f, 0.25f, 0.3f, 1f);
            GUI.DrawTexture(bar, Texture2D.whiteTexture);
            GUI.color = new Color(0.15f, 0.88f, 0.48f, 1f);
            GUI.DrawTexture(new Rect(bar.x, bar.y, bar.width * progresoTransmision, bar.height), Texture2D.whiteTexture);
            GUI.color = prev;
            GUILayout.Space(8f);
            GUILayout.Label($"Progreso: {Mathf.RoundToInt(progresoTransmision * 100f)}%", etiquetaAcento);
            GUILayout.EndArea();
        }

        private void DibujarPanelEstado(float unidad)
        {
            if (showCredits)
            {
                GUILayout.Label("CRÉDITOS – FUGA DEL MISTI", encabezado);
                GUILayout.Space(6f);
                GUILayout.Label("Curso: Game Developer 2026", lectura);
                GUILayout.Label("Integrantes: Equipo Fuga del Misti", lectura);
                GUILayout.Label("Motor: Unity 3D (2.5D)", lectura);
                GUILayout.Space(8f);
                GUILayout.Label(DatosExpedienteFinal.MensajeAmbientalFinal, lecturaPequena);
                GUILayout.Space(10f);
                if (GUILayout.Button("Volver", boton)) showCredits = false;
                return;
            }

            if (showControls)
            {
                GUILayout.Label("CONTROLES", encabezado);
                GUILayout.Label("• A / D o Flechas: Moverse lateralmente", lectura);
                GUILayout.Label("• Espacio: Saltar", lectura);
                GUILayout.Label("• Ctrl o C: Deslizarse bajo obstáculos bajos", lectura);
                GUILayout.Label("• J: Ataque rápido contra guardias, drones y Líder", lectura);
                GUILayout.Label("• K + A/D: Empujar cajas habilitadas", lectura);
                GUILayout.Label("• Shift: Activar Propulsor (consume 5% de combustible)", lectura);
                GUILayout.Label("• E o F: Recoger prueba / Activar Plataforma de Extracción", lectura);
                GUILayout.Label("• Tab: Abrir Expediente · Esc: Pausa · M: Controles", lectura);
                GUILayout.Space(8f);
                if (GUILayout.Button("Volver", boton)) showControls = false;
                return;
            }

            if (completed && nivel == 12)
            {
                GUILayout.Label("¡CAMPAÑA COMPLETADA! · EXPEDIENTE TRANSMITIDO", encabezado);
                GUILayout.Label($"Puntuación final: {score}%   ·   Golpes: {hits}   ·   Tiempo: {elapsed:0} s", etiquetaAcento);
                GUILayout.Space(6f);
                GUILayout.Label("La denuncia contra Los Corruptores del Misti ha sido enviada con éxito.", lectura);
                GUILayout.Label(DatosExpedienteFinal.MensajeAmbientalFinal, lecturaPequena);
                GUILayout.Space(8f);
                GUILayout.BeginHorizontal();
                if (GUILayout.Button("Ver Créditos", boton)) showCredits = true;
                if (GUILayout.Button("Expediente", boton))
                {
                    scrollExpediente = Vector2.zero;
                    journal = true;
                }
                if (GUILayout.Button("Reintentar Nivel 12", boton)) Restart();
                GUILayout.EndHorizontal();
                return;
            }

            GUILayout.Label(DatosExpedienteFinal.TituloNivel(nivel), encabezado);
            GUILayout.Label(completed ? "Extracción completada" : captured ? "Capturado" : "En pausa", etiquetaAcento);
            GUILayout.Label($"Puntuación {score}%   ·   Golpes {hits}/5   ·   Tiempo {elapsed:0} s   ·   Combustible {PorcentajeCombustible}%", lectura);
            GUILayout.Space(6f);

            if (paused)
            {
                GUILayout.BeginHorizontal();
                GUILayout.Label($"Volumen efectos: {Mathf.RoundToInt(audioSfx.Volumen * 100f)}%", lectura, GUILayout.Width(220f * unidad));
                audioSfx.Volumen = GUILayout.HorizontalSlider(audioSfx.Volumen, 0f, 1f);
                GUILayout.EndHorizontal();
                GUILayout.Space(6f);

                GUILayout.BeginHorizontal();
                if (GUILayout.Button("Continuar", boton)) paused = false;
                if (GUILayout.Button("Expediente", boton))
                {
                    scrollExpediente = Vector2.zero;
                    journal = true;
                }
                if (GUILayout.Button("Controles", boton)) showControls = true;
                GUILayout.EndHorizontal();
            }

            if (completed && nivel < 12 && GUILayout.Button("Siguiente nivel", boton))
                CargarSiguienteNivel();

            if (avisoCarga)
                GUILayout.Label("Registra las escenas en Build Settings ejecutando Fuga del Misti > Niveles Finales (10-12) > Generar y registrar.", lecturaPequena);

            GUILayout.BeginHorizontal();
            if (GUILayout.Button("Reintentar nivel", boton)) { avisoCarga = false; Restart(); }
            if (paused)
            {
                for (int n = 10; n <= 12; n++)
                {
                    if (n != nivel && GUILayout.Button($"Ir a Nivel {n}", boton))
                    {
                        string esc = DatosExpedienteFinal.NombreEscena(n);
                        if (Application.CanStreamedLevelBeLoaded(esc))
                            SceneManager.LoadScene(esc);
                        else
                            avisoCarga = true;
                    }
                }
            }
            GUILayout.EndHorizontal();
        }

        private void CargarSiguienteNivel()
        {
            string siguiente = DatosExpedienteFinal.NombreEscena(nivel + 1);
            if (Application.CanStreamedLevelBeLoaded(siguiente))
                SceneManager.LoadScene(siguiente);
            else
                avisoCarga = true;
        }
    }
}
