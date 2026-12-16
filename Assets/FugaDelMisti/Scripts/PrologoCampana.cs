using UnityEngine;

namespace FugaDelMisti
{
    internal sealed class PrologoCampana : System.IDisposable
    {
        private readonly Texture2D[] paginas;
        private readonly AudioSource musicaNivel;
        private readonly AudioSource audioHistoria;
        private readonly bool silencioAnterior;
        private readonly string accionFinal;
        private readonly bool permiteSaltar;
        internal const float DuracionFundido = .5f;
        private bool saliendo;
        private float oscuridad;
        private int paginaActual;
        private Vector2 vista;
        private float pausaManual = 1.5f;
        private float limite;
        private float escala = 1f;

        internal PrologoCampana(GameObject anfitrion, AudioSource musicaNivel, AudioClip musicaHistoria,
            string accionFinal, bool permiteSaltar, params Texture2D[] paginas)
        {
            this.paginas = paginas;
            this.musicaNivel = musicaNivel;
            this.accionFinal = accionFinal;
            this.permiteSaltar = permiteSaltar;
            if (musicaNivel)
            {
                silencioAnterior = musicaNivel.mute;
                musicaNivel.mute = true;
            }
            if (musicaHistoria)
            {
                audioHistoria = anfitrion.AddComponent<AudioSource>();
                audioHistoria.playOnAwake = false;
                audioHistoria.clip = musicaHistoria;
                audioHistoria.loop = true;
                audioHistoria.volume = .18f;
                audioHistoria.Play();
            }
        }

        public void Dispose()
        {
            if (audioHistoria)
            {
                audioHistoria.Stop();
                Object.Destroy(audioHistoria);
            }
            if (musicaNivel) musicaNivel.mute = silencioAnterior;
        }

        internal void Avanzar(float delta)
        {
            if (saliendo)
            {
                oscuridad = Mathf.MoveTowards(oscuridad, 1f, delta / DuracionFundido);
                return;
            }
            pausaManual = Mathf.Max(0f, pausaManual - delta);
            if (pausaManual <= 0f)
                vista.y = Mathf.Min(limite, vista.y + 29f * escala * delta);
        }

        internal bool Dibujar(string aviso = null)
        {
            var pagina = paginas[paginaActual];
            escala = Mathf.Min(Screen.width / 1120f, Screen.height / 680f);
            float ancho = 700f * escala;
            float x = (Screen.width - ancho) * .5f;
            var zona = new Rect(x, 16f * escala, ancho, Screen.height - 78f * escala);
            float anchoPagina = ancho - 20f * escala;
            float altoPagina = anchoPagina * pagina.height / pagina.width;
            limite = Mathf.Max(0f, altoPagina - zona.height);
            var boton = new GUIStyle(GUI.skin.button) { fontSize = Mathf.Max(8, Mathf.RoundToInt(17f * escala)) };
            var pie = new GUIStyle(GUI.skin.label)
            {
                alignment = TextAnchor.MiddleCenter,
                fontSize = Mathf.Max(8, Mathf.RoundToInt(16f * escala))
            };
            pie.normal.textColor = new Color(.79f, .88f, 1f);

            InterfazCampana.Caja(new Rect(0f, 0f, Screen.width, Screen.height), new Color32(46, 49, 55, 255));
            Event evento = Event.current;
            if (zona.Contains(evento.mousePosition) && (evento.type == EventType.ScrollWheel ||
                evento.type == EventType.MouseDown || evento.type == EventType.MouseDrag))
                pausaManual = 4f;

            bool habilitada = GUI.enabled;
            GUI.enabled = habilitada && !saliendo;
            vista = GUI.BeginScrollView(zona, vista, new Rect(0f, 0f, anchoPagina, altoPagina));
            GUI.DrawTexture(new Rect(0f, 0f, anchoPagina, altoPagina), pagina, ScaleMode.StretchToFill);
            GUI.EndScrollView();
            GUI.enabled = habilitada;
            if (saliendo)
            {
                DibujarOscuridad(oscuridad);
                return oscuridad >= 1f;
            }

            float y = Screen.height - 49f * escala;
            if (paginas.Length > 1 || aviso != null)
                GUI.Label(new Rect(x + 189f * escala, y, 294f * escala, 34f * escala),
                    aviso ?? $"{paginaActual + 1} / {paginas.Length}", pie);
            if (permiteSaltar && (GUI.Button(new Rect(x, y, 186f * escala, 34f * escala), "Saltar historia", boton) ||
                (evento.type == EventType.KeyDown && evento.keyCode == KeyCode.Escape)))
            {
                if (evento.type == EventType.KeyDown) evento.Use();
                saliendo = true;
                return false;
            }

            bool ultimaPagina = paginaActual == paginas.Length - 1;
            if (!GUI.Button(new Rect(x + ancho - 208f * escala, y, 208f * escala, 34f * escala),
                ultimaPagina ? accionFinal : "Siguiente página", boton))
                return false;

            if (ultimaPagina)
            {
                if (!permiteSaltar) return true;
                saliendo = true;
                return false;
            }
            paginaActual++;
            vista = Vector2.zero;
            limite = 0f;
            pausaManual = 1.5f;
            return false;
        }
        internal static void DibujarOscuridad(float opacidad)
        {
            float alpha = Mathf.SmoothStep(0f, 1f, opacidad);
            InterfazCampana.Caja(new Rect(0f, 0f, Screen.width, Screen.height), new Color(0f, 0f, 0f, alpha));
        }
    }
}
