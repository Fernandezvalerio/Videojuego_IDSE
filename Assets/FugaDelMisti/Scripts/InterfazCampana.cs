using System;
using FugaDelMisti.NivelesFinales;
using UnityEngine;

namespace FugaDelMisti
{
    internal sealed class InterfazCampana
    {
        internal static readonly Color Tinta = new(0.035f, 0.077f, 0.105f);
        internal static readonly Color Oro = new(0.99f, 0.78f, 0.43f);
        internal static readonly Color Turquesa = new(0.32f, 0.82f, 0.75f);
        private GUIStyle cuerpo, detalle, encabezado, etiqueta, boton;
        private int fuente;
        private Vector2 desplazamiento;
        private int categoriaFiltro;
        private static readonly string[] Categorias =
        {
            "Todas", "Fotografías", "Muestras", "Documentos", "Registros", "Archivos digitales"
        };

        private static float Escala => Mathf.Clamp(Mathf.Min(Screen.width / 1100f, Screen.height / 660f), 0.68f, 2.5f);

        internal void ReiniciarScroll() => desplazamiento = Vector2.zero;

        private void Preparar(float escala)
        {
            int medida = Mathf.RoundToInt(16f * escala);
            if (fuente == medida && cuerpo != null) return;
            fuente = medida;
            cuerpo = new GUIStyle(GUI.skin.label) { fontSize = medida, wordWrap = true };
            cuerpo.normal.textColor = Color.white;
            detalle = new GUIStyle(cuerpo) { fontSize = Mathf.RoundToInt(14f * escala) };
            detalle.normal.textColor = new Color(0.79f, 0.88f, 0.91f);
            encabezado = new GUIStyle(cuerpo) { fontSize = Mathf.RoundToInt(25f * escala), fontStyle = FontStyle.Bold };
            etiqueta = new GUIStyle(cuerpo) { fontStyle = FontStyle.Bold };
            etiqueta.normal.textColor = Oro;
            boton = new GUIStyle(GUI.skin.button) { fontSize = medida };
        }

        internal void Hud(int nivel, float combustible, int puntaje, int golpes, int recogidas, int total,
            string estado, Camera camara, Vector3 jugador, bool reservarDerecha)
        {
            float escala = Escala;
            Preparar(escala);
            float margen = 12f * escala;
            float ancho = Mathf.Min(315f * escala, (Screen.width - margen * 3f) * (reservarDerecha ? 0.5f : 1f));
            float texto = ancho - margen * 2f;
            var titulo = new GUIContent($"{nivel:00}   {RutaCampana.Titulo(nivel)}");
            var recursos = new GUIContent($"Combustible {Mathf.CeilToInt(combustible * 100f)}%   ·   Evidencias {recogidas}/{total}");
            var puntuacion = new GUIContent($"Puntaje {puntaje}%   ·   Golpes {golpes}/5");
            var objetivo = new GUIContent(estado ?? string.Empty);
            float alto = etiqueta.CalcHeight(titulo, texto) + detalle.CalcHeight(recursos, texto) +
                detalle.CalcHeight(puntuacion, texto) + detalle.CalcHeight(objetivo, texto) + 27f * escala;
            var area = new Rect(margen, margen, ancho, alto);
            if (camara)
            {
                Vector3 vista = camara.WorldToViewportPoint(jugador);
                var punto = new Vector2(vista.x * Screen.width, (1f - vista.y) * Screen.height);
                if (new Rect(0f, 0f, area.xMax + 32f * escala, area.yMax + 35f * escala).Contains(punto))
                {
                    if (reservarDerecha) area.y = Mathf.Min(Screen.height - alto - margen, area.yMax + margen);
                    else area.x = Screen.width - ancho - margen;
                }
            }

            Caja(area, new Color(Tinta.r, Tinta.g, Tinta.b, 0.79f));
            Caja(new Rect(area.x, area.y, 2f * escala, alto), Turquesa);
            float x = area.x + margen;
            float y = Linea(titulo, etiqueta, x, area.y + 6f * escala, texto);
            y = Linea(recursos, detalle, x, y, texto);
            var barra = new Rect(x, y + 4f * escala, texto, 4f * escala);
            Caja(barra, new Color(0.21f, 0.28f, 0.32f));
            barra.width *= Mathf.Clamp01(combustible);
            Caja(barra, combustible < 0.15f ? Oro : Turquesa);
            y = Linea(puntuacion, detalle, x, y + 10f * escala, texto);
            Linea(objetivo, detalle, x, y, texto);
        }

        internal bool Expediente(int nivel, Func<DefinicionPrueba, bool> recogida, string estadoJefe = null)
        {
            float escala = Escala;
            Preparar(escala);
            float ancho = Mathf.Min(760f * escala, Screen.width - 24f);
            float alto = Mathf.Min(540f * escala, Screen.height - 24f);
            var area = new Rect((Screen.width - ancho) / 2f, (Screen.height - alto) / 2f, ancho, alto);
            Caja(new Rect(0, 0, Screen.width, Screen.height), new Color(0f, 0f, 0f, 0.46f));
            Caja(area, new Color(Tinta.r, Tinta.g, Tinta.b, 0.98f));
            float margen = 14f * escala;
            GUILayout.BeginArea(new Rect(area.x + margen, area.y + margen, ancho - margen * 2f, alto - margen * 2f));
            GUILayout.Label("Expediente de denuncia", encabezado);
            desplazamiento = GUILayout.BeginScrollView(desplazamiento);
            GUILayout.Label("Evidencias de este nivel", etiqueta);
            foreach (var prueba in DatosExpedienteFinal.PruebasDeNivel(nivel))
            {
                bool obtenida = recogida(prueba);
                GUILayout.Label($"{prueba.Id} · {prueba.Nombre}", obtenida ? etiqueta : cuerpo);
                GUILayout.Label(obtenida ? "Recogida" : prueba.Obligatoria
                    ? "Pendiente · necesaria para extraer" : "Pendiente · opcional", detalle);
            }
            if (!string.IsNullOrEmpty(estadoJefe))
                GUILayout.Label(estadoJefe, detalle);

            GUILayout.Space(10f * escala);
            GUILayout.Label("Expediente general", etiqueta);
            bool Obtenida(DefinicionPrueba prueba) => prueba.Nivel == nivel
                ? recogida(prueba) : DatosExpedienteFinal.EstaPruebaConfirmada(prueba);

            int total = DatosExpedienteFinal.TodasLasPruebas.Length;
            int reunidas = 0;
            foreach (var prueba in DatosExpedienteFinal.TodasLasPruebas)
                if (Obtenida(prueba)) reunidas++;
            string estado = reunidas == total ? "Expediente completo y listo para denuncia" : "Expediente en curso";
            GUILayout.Label($"Pruebas reunidas: {reunidas}/{total}   ·   {estado}", cuerpo);

            categoriaFiltro = GUILayout.SelectionGrid(categoriaFiltro, Categorias, Screen.width < 650 ? 2 : 3, boton);
            foreach (var prueba in DatosExpedienteFinal.TodasLasPruebas)
            {
                if (categoriaFiltro != 0 && (int)prueba.Categoria != categoriaFiltro - 1) continue;
                bool obtenida = Obtenida(prueba);
                GUILayout.Label($"{(obtenida ? "✓" : "○")} [{prueba.Id}] {prueba.Nombre}  (Nivel {prueba.Nivel} · {prueba.Tipo})",
                    obtenida ? etiqueta : cuerpo);
                GUILayout.Label(obtenida ? prueba.Descripcion : "Pendiente por recolectar en el recorrido.", detalle);
                GUILayout.Space(4f * escala);
            }
            GUILayout.EndScrollView();
            bool volver = GUILayout.Button("Volver (Tab / Esc)", boton, GUILayout.Height(34f * escala));
            GUILayout.EndArea();
            return volver;
        }

        private static float Linea(GUIContent texto, GUIStyle estilo, float x, float y, float ancho)
        {
            float alto = estilo.CalcHeight(texto, ancho);
            GUI.Label(new Rect(x, y, ancho, alto), texto, estilo);
            return y + alto;
        }

        internal static void Caja(Rect rect, Color color)
        {
            Color anterior = GUI.color;
            GUI.color = color;
            GUI.DrawTexture(rect, Texture2D.whiteTexture);
            GUI.color = anterior;
        }
    }
}
