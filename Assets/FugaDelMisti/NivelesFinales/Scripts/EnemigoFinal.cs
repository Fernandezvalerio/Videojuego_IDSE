using UnityEngine;

namespace FugaDelMisti.NivelesFinales
{
    public enum TipoEnemigo
    {
        GuardiaEstatico,
        GuardiaPatrullero,
        DronVigilancia,
        JefeLider
    }

    public sealed class EnemigoFinal : MonoBehaviour
    {
        public TipoEnemigo tipo = TipoEnemigo.GuardiaPatrullero;
        public string nombreEnemigo = "Guardia";
        public int vidaMaxima = 1;
        public float rangoPatrulla = 2.0f;
        public float velocidadPatrulla = 1.9f;
        public float amplitudVuelo = 0.35f;
        public Collider colisionador;
        public Renderer indicadorAlerta;
        public Light luzAlerta;

        [Header("Configuración de Jefe")]
        public bool esJefeFinal;
        public float arenaMinX;
        public float arenaMaxX;
        public float distanciaActivacion = 13f;
        public Transform zonaOndaSismica;
        public Collider colisionadorOnda;
        public GameObject[] desbloquearAlDerrotar;
        public GameObject[] activarAlDerrotar;

        public int VidaActual { get; private set; }
        public bool Vivo => VidaActual > 0;
        public bool esJefe => tipo == TipoEnemigo.JefeLider;
        public int Sentido { get; private set; } = -1;
        public bool EnCombateActivo { get; private set; }
        public string EstadoJefeTexto { get; private set; } = string.Empty;

        private Vector3 origen;
        private int faseJefe; // 0=acecho, 1=aviso embestida, 2=embestida, 3=recuperacion, 4=aviso salto, 5=salto sismico, 6=onda activa
        private float temporizadorFase;
        private float direccionEmbestida = -1f;
        private float tiempoFlash;
        private float tiempoAlertaDron;
        private float velocidadVerticalJefe;
        private bool avisoSonoroEnviado;
        private AudioSinteticoFinal audio;

        private void Awake()
        {
            origen = transform.position;
            if (!colisionador) colisionador = GetComponent<Collider>();
            ReiniciarEstado();
        }

        public void AsignarAudio(AudioSinteticoFinal audioRef)
        {
            audio = audioRef;
        }

        public void ReiniciarEstado()
        {
            VidaActual = Mathf.Max(1, vidaMaxima);
            transform.position = origen;
            Sentido = -1;
            faseJefe = 0;
            temporizadorFase = 1.1f;
            tiempoFlash = 0f;
            tiempoAlertaDron = 0f;
            velocidadVerticalJefe = 0f;
            EnCombateActivo = false;
            EstadoJefeTexto = string.Empty;
            avisoSonoroEnviado = false;
            gameObject.SetActive(true);
            if (colisionador) colisionador.enabled = true;
            if (zonaOndaSismica) zonaOndaSismica.gameObject.SetActive(false);

            if (desbloquearAlDerrotar != null)
            {
                foreach (var obj in desbloquearAlDerrotar)
                    if (obj) obj.SetActive(true);
            }
            if (activarAlDerrotar != null)
            {
                foreach (var obj in activarAlDerrotar)
                    if (obj) obj.SetActive(false);
            }
            ActualizarColorIndicador(new Color(0.95f, 0.55f, 0.15f), 0.8f);
        }

        public void ActualizarEnemigo(float dt, float elapsed, Transform jugador)
        {
            if (!Vivo) return;

            if (tiempoFlash > 0f)
                tiempoFlash -= dt;

            switch (tipo)
            {
                case TipoEnemigo.GuardiaEstatico:
                    if (jugador)
                        Sentido = jugador.position.x >= transform.position.x ? 1 : -1;
                    float pulso = 0.5f + 0.5f * Mathf.Sin(elapsed * 3.5f);
                    ActualizarColorIndicador(Color.Lerp(new Color(0.9f, 0.55f, 0.1f), new Color(1f, 0.25f, 0.15f), pulso), 1.0f);
                    break;

                case TipoEnemigo.GuardiaPatrullero:
                    float prevX = transform.position.x;
                    float nuevoX = origen.x + Mathf.Sin(elapsed * (velocidadPatrulla * 0.7f)) * rangoPatrulla;
                    transform.position = new Vector3(nuevoX, origen.y, origen.z);
                    if (Mathf.Abs(nuevoX - prevX) > 0.0005f)
                        Sentido = nuevoX > prevX ? 1 : -1;
                    break;

                case TipoEnemigo.DronVigilancia:
                    float dx = Mathf.Sin(elapsed * (velocidadPatrulla * 0.65f)) * rangoPatrulla;
                    float dy = Mathf.Sin(elapsed * 2.8f) * amplitudVuelo;
                    float dronPrevX = transform.position.x;
                    transform.position = new Vector3(origen.x + dx, origen.y + dy, origen.z);
                    if (Mathf.Abs(transform.position.x - dronPrevX) > 0.0005f)
                        Sentido = transform.position.x > dronPrevX ? 1 : -1;
                    transform.rotation = Quaternion.Euler(0f, Sentido > 0 ? 0f : 180f, Mathf.Sin(elapsed * 3f) * 5f);

                    bool cerca = jugador && Vector3.Distance(jugador.position, transform.position) < 5.5f;
                    if (cerca)
                    {
                        tiempoAlertaDron += dt;
                        if (!avisoSonoroEnviado)
                        {
                            avisoSonoroEnviado = true;
                            if (audio) audio.Reproducir(TipoSonidoFinal.DronAlerta, 0.7f);
                        }
                        bool destello = Mathf.Repeat(elapsed * 8f, 1f) > 0.45f;
                        ActualizarColorIndicador(destello ? Color.red : new Color(1f, 0.65f, 0.1f), destello ? 2.6f : 1.0f);
                    }
                    else
                    {
                        avisoSonoroEnviado = false;
                        ActualizarColorIndicador(new Color(1f, 0.58f, 0.12f), 1.1f);
                    }
                    break;

                case TipoEnemigo.JefeLider:
                    ActualizarJefe(dt, elapsed, jugador);
                    break;
            }
        }

        private void ActualizarJefe(float dt, float elapsed, Transform jugador)
        {
            if (!jugador) return;

            if (!EnCombateActivo)
            {
                float distX = Mathf.Abs(jugador.position.x - transform.position.x);
                if (jugador.position.x >= arenaMinX - 1.5f && distX <= distanciaActivacion)
                {
                    EnCombateActivo = true;
                    faseJefe = 0;
                    temporizadorFase = 1.2f;
                    EstadoJefeTexto = "Acechando";
                }
                return;
            }

            bool enfurecido = VidaActual <= Mathf.CeilToInt(vidaMaxima * 0.5f);
            float factorRitmo = enfurecido ? 1.22f : 1f;
            temporizadorFase -= dt;

            switch (faseJefe)
            {
                case 0: // Acecho hacia el jugador
                    EstadoJefeTexto = enfurecido ? "Líder en alerta máxima" : "En guardia";
                    float objetivoX = Mathf.Clamp(jugador.position.x, arenaMinX + 0.8f, arenaMaxX - 0.8f);
                    float diff = objetivoX - transform.position.x;
                    Sentido = diff >= 0f ? 1 : -1;
                    if (Mathf.Abs(diff) > 2.2f)
                    {
                        float paso = Sentido * (2.6f * factorRitmo) * dt;
                        float nextX = Mathf.Clamp(transform.position.x + paso, arenaMinX + 0.6f, arenaMaxX - 0.6f);
                        transform.position = new Vector3(nextX, origen.y, origen.z);
                    }
                    ActualizarColorIndicador(new Color(0.95f, 0.55f, 0.1f), 1.4f);

                    if (temporizadorFase <= 0f)
                    {
                        direccionEmbestida = jugador.position.x >= transform.position.x ? 1f : -1f;
                        Sentido = direccionEmbestida >= 0f ? 1 : -1;
                        avisoSonoroEnviado = false;
                        if (esJefeFinal && enfurecido && Random.value > 0.45f)
                        {
                            faseJefe = 4; // Salto sísmico telegrafiado
                            temporizadorFase = 0.85f;
                        }
                        else
                        {
                            faseJefe = 1; // Aviso de embestida
                            temporizadorFase = 0.85f;
                        }
                    }
                    break;

                case 1: // Aviso visual antes de embestir
                    EstadoJefeTexto = "¡Prepara embestida!";
                    if (!avisoSonoroEnviado)
                    {
                        avisoSonoroEnviado = true;
                        if (audio) audio.Reproducir(TipoSonidoFinal.DronAlerta, 0.9f);
                    }
                    bool parpadeo = Mathf.Repeat(elapsed * 12f, 1f) > 0.4f;
                    ActualizarColorIndicador(parpadeo ? Color.red : Color.yellow, 3.0f);
                    if (temporizadorFase <= 0f)
                    {
                        faseJefe = 2;
                        temporizadorFase = 0.85f;
                    }
                    break;

                case 2: // Embestida rápida
                    EstadoJefeTexto = "¡Embestida!";
                    ActualizarColorIndicador(Color.red, 3.2f);
                    float velCarga = (esJefeFinal ? 10.5f : 9.0f) * factorRitmo;
                    float xCarga = Mathf.Clamp(transform.position.x + direccionEmbestida * velCarga * dt, arenaMinX + 0.6f, arenaMaxX - 0.6f);
                    transform.position = new Vector3(xCarga, origen.y, origen.z);
                    if (temporizadorFase <= 0f || xCarga <= arenaMinX + 0.65f || xCarga >= arenaMaxX - 0.65f)
                    {
                        faseJefe = 3;
                        temporizadorFase = enfurecido ? 1.35f : 1.75f;
                    }
                    break;

                case 3: // Ventana de vulnerabilidad
                    EstadoJefeTexto = "Vulnerable · ¡Ataca (J)!";
                    ActualizarColorIndicador(new Color(0.25f, 0.78f, 1f), 1.8f);
                    if (temporizadorFase <= 0f)
                    {
                        faseJefe = 0;
                        temporizadorFase = enfurecido ? 0.9f : 1.3f;
                    }
                    break;

                case 4: // Aviso salto sísmico (solo Jefe Final)
                    EstadoJefeTexto = "¡Salto sísmico! Salta o usa propulsor";
                    if (!avisoSonoroEnviado)
                    {
                        avisoSonoroEnviado = true;
                        if (audio) audio.Reproducir(TipoSonidoFinal.DronAlerta, 1f);
                    }
                    ActualizarColorIndicador(Color.magenta, 3.0f);
                    if (temporizadorFase <= 0f)
                    {
                        faseJefe = 5;
                        velocidadVerticalJefe = 10.2f;
                        temporizadorFase = 2.0f;
                    }
                    break;

                case 5: // En el aire hacia jugador
                    EstadoJefeTexto = "¡Impacto inminente!";
                    velocidadVerticalJefe -= 22f * dt;
                    float xSalto = Mathf.Clamp(transform.position.x + direccionEmbestida * 4.5f * dt, arenaMinX + 0.8f, arenaMaxX - 0.8f);
                    float ySalto = transform.position.y + velocidadVerticalJefe * dt;
                    if (ySalto <= origen.y)
                    {
                        ySalto = origen.y;
                        transform.position = new Vector3(xSalto, ySalto, origen.z);
                        if (zonaOndaSismica)
                        {
                            zonaOndaSismica.position = new Vector3(xSalto, origen.y + 0.18f, origen.z);
                            zonaOndaSismica.gameObject.SetActive(true);
                        }
                        if (audio) audio.Reproducir(TipoSonidoFinal.Impacto, 0.95f);
                        faseJefe = 6;
                        temporizadorFase = 0.55f;
                    }
                    else
                    {
                        transform.position = new Vector3(xSalto, ySalto, origen.z);
                    }
                    break;

                case 6: // Onda sísmica activa brevemente
                    EstadoJefeTexto = "¡Onda de choque!";
                    if (zonaOndaSismica)
                    {
                        float s = 1f + (0.55f - Mathf.Max(0f, temporizadorFase)) * 4.5f;
                        zonaOndaSismica.localScale = new Vector3(s, 0.28f, 1.8f);
                    }
                    if (temporizadorFase <= 0f)
                    {
                        if (zonaOndaSismica) zonaOndaSismica.gameObject.SetActive(false);
                        faseJefe = 3;
                        temporizadorFase = 1.6f;
                    }
                    break;
            }
        }

        public bool RecibirGolpe(int dano, float direccionEmpuje)
        {
            if (!Vivo) return false;
            VidaActual = Mathf.Max(0, VidaActual - dano);
            tiempoFlash = 0.25f;

            if (esJefe)
            {
                if (audio) audio.Reproducir(TipoSonidoFinal.JefeGolpe, 1f);
                float retroceso = Mathf.Clamp(transform.position.x + direccionEmpuje * 0.6f, arenaMinX + 0.6f, arenaMaxX - 0.6f);
                transform.position = new Vector3(retroceso, transform.position.y, transform.position.z);
            }
            else
            {
                if (audio) audio.Reproducir(TipoSonidoFinal.Ataque, 1f);
            }

            if (VidaActual <= 0)
            {
                if (colisionador) colisionador.enabled = false;
                if (zonaOndaSismica) zonaOndaSismica.gameObject.SetActive(false);
                if (desbloquearAlDerrotar != null)
                {
                    foreach (var obj in desbloquearAlDerrotar)
                        if (obj) obj.SetActive(false);
                }
                if (activarAlDerrotar != null)
                {
                    foreach (var obj in activarAlDerrotar)
                        if (obj) obj.SetActive(true);
                }
                gameObject.SetActive(false);
                return true;
            }
            return false;
        }

        public bool OndaSismicaDanina(Bounds playerBounds)
        {
            if (!Vivo || !esJefe || faseJefe != 6 || !zonaOndaSismica || !zonaOndaSismica.gameObject.activeSelf)
                return false;
            if (colisionadorOnda) return colisionadorOnda.bounds.Intersects(playerBounds);
            return false;
        }

        private void ActualizarColorIndicador(Color color, float intensidad)
        {
            if (indicadorAlerta)
            {
                var mat = indicadorAlerta.material;
                Color c = tiempoFlash > 0f ? Color.white : color;
                if (mat.HasProperty("_Color")) mat.color = c;
                if (mat.HasProperty("_BaseColor")) mat.SetColor("_BaseColor", c);
            }
            if (luzAlerta)
            {
                luzAlerta.color = color;
                luzAlerta.intensity = intensidad;
            }
        }
    }
}
