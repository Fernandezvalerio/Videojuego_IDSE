using UnityEngine;

namespace FugaDelMisti
{
    internal sealed class PrologoCampana
    {
        private static readonly string[] Relato =
        {
            "Soy Alex. En Arequipa me conocen como El Mensajero. Reparto encargos por las azoteas del centro y conozco los caminos que llevan al río Chili.",
            "Una mañana vi un líquido oscuro saliendo de las tuberías del Consorcio Ladera. La empresa decía tratar sus residuos, pero los vertía a escondidas. En el barrio los llaman los Corruptores del Misti.",
            "Los vecinos me contaron que el agua había cambiado. Sin pruebas, la empresa podía negarlo todo. Empecé a fotografiar las descargas y a seguir el rastro de sus cargamentos.",
            "Necesito reunir fotografías, muestras y documentos para demostrar de dónde vienen los vertidos y presentar una denuncia. La primera prueba está en las azoteas del centro."
        };

        private readonly Texture2D comic;
        private Vector2 vista;
        private float pausaManual;
        private float limite;
        private float escala = 1f;

        internal PrologoCampana(Texture2D comic) => this.comic = comic;

        internal void Avanzar(float delta)
        {
            pausaManual = Mathf.Max(0f, pausaManual - delta);
            if (pausaManual <= 0f)
                vista.y = Mathf.Min(limite, vista.y + 34f * escala * delta);
        }

        internal bool Dibujar()
        {
            escala = Mathf.Clamp(Mathf.Min(Screen.width / 1120f, Screen.height / 680f), .52f, 1.6f);
            float ancho = Mathf.Min(860f * escala, Screen.width - 28f);
            float x = (Screen.width - ancho) * .5f;
            float margen = 12f * escala;
            var zona = new Rect(x, 54f * escala, ancho, Screen.height - 112f * escala);
            float anchoPagina = ancho - 23f * escala;
            float vineta = anchoPagina * comic.height / comic.width / Relato.Length;
            var texto = new GUIStyle(GUI.skin.label)
            {
                wordWrap = true,
                fontSize = Mathf.RoundToInt(19f * escala),
                alignment = TextAnchor.MiddleLeft
            };
            texto.normal.textColor = new Color(.17f, .10f, .074f);
            var titulo = new GUIStyle(texto) { alignment = TextAnchor.MiddleCenter, fontStyle = FontStyle.Bold };
            titulo.normal.textColor = new Color(1f, .87f, .62f);
            var boton = new GUIStyle(GUI.skin.button) { fontSize = Mathf.RoundToInt(16f * escala) };
            float altoTotal = Relato.Length * vineta;
            foreach (var parrafo in Relato)
                altoTotal += texto.CalcHeight(new GUIContent(parrafo), anchoPagina - margen * 2f) + margen * 3f;

            limite = Mathf.Max(0f, altoTotal - zona.height);
            InterfazCampana.Caja(new Rect(0f, 0f, Screen.width, Screen.height), new Color(.085f, .055f, .044f));
            GUI.Label(new Rect(x, 5f * escala, ancho, 42f * escala), "FUGA DEL MISTI · PRÓLOGO", titulo);

            Event evento = Event.current;
            if (zona.Contains(evento.mousePosition) && (evento.type == EventType.ScrollWheel ||
                evento.type == EventType.MouseDown || evento.type == EventType.MouseDrag))
                pausaManual = 4f;

            vista = GUI.BeginScrollView(zona, vista, new Rect(0f, 0f, anchoPagina, altoTotal));
            float y = 0f;
            for (int i = 0; i < Relato.Length; i++)
            {
                float fraccion = 1f / Relato.Length;
                GUI.DrawTextureWithTexCoords(new Rect(0f, y, anchoPagina, vineta), comic,
                    new Rect(0f, 1f - (i + 1) * fraccion, 1f, fraccion));
                y += vineta;
                var contenido = new GUIContent(Relato[i]);
                float alto = texto.CalcHeight(contenido, anchoPagina - margen * 2f);
                InterfazCampana.Caja(new Rect(0f, y, anchoPagina, alto + margen * 2f), new Color(.95f, .87f, .71f));
                GUI.Label(new Rect(margen, y + margen, anchoPagina - margen * 2f, alto), contenido, texto);
                y += alto + margen * 3f;
            }
            GUI.EndScrollView();

            bool fin = vista.y >= limite - 2f;
            return GUI.Button(new Rect(x + ancho - 178f * escala, Screen.height - 49f * escala,
                178f * escala, 36f * escala), fin ? "Empezar nivel 1" : "Saltar prólogo", boton)
                || (evento.type == EventType.KeyDown && evento.keyCode == KeyCode.Escape);
        }
    }
}
