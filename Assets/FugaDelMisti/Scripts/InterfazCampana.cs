using System;
using System.Collections.Generic;
using FugaDelMisti.NivelesFinales;
using UnityEngine;

namespace FugaDelMisti
{
    internal sealed class InterfazCampana
    {
        internal static readonly Color Tinta = new(0.035f, 0.077f, 0.105f);
        internal static readonly Color Oro = new(0.99f, 0.78f, 0.43f);
        internal static readonly Color Turquesa = new(0.32f, 0.82f, 0.75f);
        private GUIStyle cuerpo, detalle, etiqueta;
        private int fuente;
        private int nivelExpediente;
        private string pruebaSeleccionada;
        private float escalaExpediente;
        private GUIStyle escenaExpediente, contextoExpediente, textoExpediente, nombrePrueba, contadorExpediente;
        private static ImagenesExpediente imagenesExpediente;
        private AudioSource audioExpediente;
        // Orden por filas de IlustracionesPruebas.png.
        private static readonly string[] PruebasIlustradas =
        {
            "PR-001", "PR-002", "PR-003", "PR-004",
            "PR-005", "PR-006", "PR-011", "PR-007",
            "PR-008", "PR-012", "PR-009", "PR-010",
            "PR-016", "PR-017", "PR-018", "PR-019"
        };

        private static readonly (string Nombre, string Desafio)[] FichasExpediente =
        {
            ("Azoteas del Centro I", "Movimiento, salto, recolección y extracción entre guardias dormidos."),
            ("Azoteas del Centro II", "Saltos más largos, propulsor y baterías."),
            ("Túneles del Sistema de Agua I", "Puertas móviles y tuberías de vapor."),
            ("Túneles del Sistema de Agua II", "Patrullas y obstáculos temporizados."),
            ("Mercado y Zona de Reciclaje I", "Enemigos en grupos y maquinaria de reciclaje."),
            ("Mercado y Zona de Reciclaje II", "Combate y plataformas más complejas."),
            ("Zona Industrial I", "Primeros drones y maquinaria pesada."),
            ("Zona Industrial II", "Drones combinados con obstáculos móviles."),
            ("Borde del Misti I", "Parkour vertical, viento y plataformas elevadas."),
            ("Borde del Misti II", "Recorrido vertical más exigente y enemigos."),
            ("La Huida I", "Ingreso al área de operaciones y enfrentamiento con el líder."),
            ("La Huida II", "Combate final, persecución y llegada a la extracción.")
        };

        private static float Escala => Mathf.Clamp(Mathf.Min(Screen.width / 1100f, Screen.height / 660f), 0.68f, 2.5f);

        internal void ReiniciarExpediente()
        {
            nivelExpediente = 0;
            pruebaSeleccionada = null;
        }

        private void Preparar(float escala)
        {
            int medida = Mathf.RoundToInt(16f * escala);
            if (fuente == medida && cuerpo != null) return;
            fuente = medida;
            cuerpo = new GUIStyle(GUI.skin.label) { fontSize = medida, wordWrap = true };
            cuerpo.normal.textColor = Color.white;
            detalle = new GUIStyle(cuerpo) { fontSize = Mathf.RoundToInt(14f * escala) };
            detalle.normal.textColor = new Color(0.79f, 0.88f, 0.91f);
            etiqueta = new GUIStyle(cuerpo) { fontStyle = FontStyle.Bold };
            etiqueta.normal.textColor = Oro;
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

        internal bool Expediente(int nivel, Func<DefinicionPrueba, bool> recogida, string estadoJefe = null, bool soloNivel = false, Action sonar = null, GameObject anfitrion = null)
        {
            if (!imagenesExpediente) imagenesExpediente = Resources.Load<ImagenesExpediente>("ImagenesExpediente");

            bool Pulsado(bool pulsado)
            {
                if (!pulsado) return false;
                if (sonar != null) sonar();
                else if (anfitrion && imagenesExpediente && imagenesExpediente.Clic)
                {
                    float volumen = Mathf.Clamp01(PlayerPrefs.GetFloat(MenuPrincipal.ClaveEfectos, .19f));
                    if (volumen > 0f)
                    {
                        if (!audioExpediente)
                        {
                            audioExpediente = anfitrion.AddComponent<AudioSource>();
                            audioExpediente.playOnAwake = false;
                        }
                        audioExpediente.PlayOneShot(imagenesExpediente.Clic, volumen);
                    }
                }
                return true;
            }

            if (soloNivel || nivelExpediente == 0) nivelExpediente = Mathf.Clamp(nivel, 1, FichasExpediente.Length);

            if (!imagenesExpediente || !imagenesExpediente.Marco)
                return Pulsado(GUI.Button(new Rect(24, 24, 170, 42), "Volver al juego"));

            const float ancho = 1672f;
            const float alto = 941f;
            Rect recorte = soloNivel ? new Rect(630, 160, 987, 751) : new Rect(0, 0, ancho, alto);
            float margen = soloNivel ? .78f : 1f;
            float u = margen * Mathf.Min(Screen.width / recorte.width, Screen.height / recorte.height);
            if (u <= 0f) return false;
            PrepararExpediente(u);
            float x = (Screen.width - recorte.width*u) / 2f - recorte.x*u;
            float y = (Screen.height - recorte.height*u) / 2f - recorte.y*u;
            Rect R(float izquierda, float arriba, float w, float h) => new(x + izquierda*u, y + arriba*u, w*u, h*u);
            void Fragmento(Rect destino, Rect origen)
            {
                var uv = new Rect(origen.x / ancho, 1f - origen.yMax / alto, origen.width / ancho, origen.height / alto);
                GUI.DrawTextureWithTexCoords(destino, imagenesExpediente.Marco, uv);
            }

            var todas = DatosExpedienteFinal.TodasLasPruebas;
            bool Obtenida(DefinicionPrueba prueba) =>
                DatosExpedienteFinal.EstaPruebaConfirmada(prueba) || (prueba.Nivel == nivel && recogida(prueba));
            Caja(new Rect(0, 0, Screen.width, Screen.height), new Color(.008f,.02f,.047f,soloNivel ? .64f : .82f));
            if (soloNivel)
            {
                PrepararResultado(u);
                var marco = R(630, 160, 987, 707);
                Fragmento(marco, new Rect(630, 160, 987, 707));
            }
            else Fragmento(R(0, 0, ancho, alto), recorte);
            var tinta = new Color(.023f,.067f,.145f);
            if (!soloNivel)
            {
                int reunidas = 0;
                foreach (var prueba in todas)
                    if (Obtenida(prueba)) reunidas++;

                // Se conservan los marcos y la composición impresos. Solo se redibujan las zonas variables.
                Caja(R(1349, 62, 225, 39), tinta);
                GUI.Label(R(1335, 61, 228, 39), $"{reunidas} / {todas.Length} pruebas", contadorExpediente);
                Caja(R(1145, 112, 432, 17), new Color(.025f,.106f,.22f));
                float avance = 432f * reunidas / Mathf.Max(1, todas.Length);
                if (avance > 0f) Caja(R(1145, 112, avance, 17), AzulResultado);

                // La referencia trae el nivel 4 iluminado. Se usa el marco neutro del nivel 3 con su rótulo original.
                Fragmento(R(338, 279, 277, 106), new Rect(65, 279, 277, 106));
                Fragmento(R(362, 302, 234, 62), new Rect(362, 302, 234, 62));
                for (int i = 0; i < FichasExpediente.Length; i++)
                {
                    int destino = i + 1;
                    Rect tile = R(73 + i % 2 * 273, 186 + i / 2 * 102, 262, 90);
                    if (Pulsado(GUI.Button(tile, GUIContent.none, GUIStyle.none)))
                    {
                        nivelExpediente = destino;
                        pruebaSeleccionada = null;
                    }
                    if (destino == nivelExpediente) BrilloImagen(tile, u);
                }

            }

            var ficha = FichasExpediente[nivelExpediente - 1];
            Caja(R(663, 173, 908, 58), tinta);
            GUI.Label(R(669, 173, 903, 55), $"{nivelExpediente:00} · {ficha.Nombre}", escenaExpediente);
            Rect panorama = soloNivel ? R(654, 236, 938, 237) : R(664, 246, 916, 216);
            if (nivelExpediente != 4)
            {
                if (soloNivel) Caja(R(650, 233, 946, 244), tinta);
                DibujarEscenario(panorama, nivelExpediente);
                if (soloNivel) BrilloImagen(panorama, u);
            }
            if (!soloNivel) BrilloImagen(panorama, u);
            Caja(R(893, 482, 688, 54), tinta);
            GUI.Label(R(901, 484, 670, 48), ficha.Desafio, textoExpediente);
            Caja(R(676, 565, 279, 34), tinta);
            GUI.Label(R(682, 565, 271, 34), "Pruebas", contextoExpediente);

            // Retira las pruebas de ejemplo de la maqueta y conserva el marco neutro de sus tarjetas.
            Caja(R(644, 605, 956, 239), tinta);
            var pruebas = DatosExpedienteFinal.PruebasDeNivel(nivelExpediente);
            DefinicionPrueba elegida = null;
            for (int i = 0; i < pruebas.Count; i++)
            {
                var prueba = pruebas[i];
                int indice = Array.IndexOf(PruebasIlustradas, prueba.Id);
                float anchoTarjeta = 954f / Mathf.Max(2, pruebas.Count) - 9f;
                float tarjetaX = 650 + i * (anchoTarjeta + 9f);
                Rect tarjeta = R(tarjetaX, 613, anchoTarjeta, 222);
                bool obtenida = Obtenida(prueba);
                Fragmento(tarjeta, new Rect(1126, 613, 470, 223));
                Rect foto = R(tarjetaX + 5, 617, anchoTarjeta - 11, 159);
                if (imagenesExpediente.Pruebas && indice >= 0)
                {
                    const float margenAtlas = .0015f;
                    var region = new Rect(indice % 4 * .25f + margenAtlas, (3 - indice / 4) * .25f + margenAtlas,
                        .25f - 2*margenAtlas, .25f - 2*margenAtlas);
                    DibujarRegion(foto, imagenesExpediente.Pruebas, region);
                }
                if (!obtenida) Caja(foto, new Color(.012f,.034f,.08f,.44f));
                if (Pulsado(GUI.Button(tarjeta, GUIContent.none, GUIStyle.none)))
                    pruebaSeleccionada = pruebaSeleccionada == prueba.Id ? null : prueba.Id;
                if (prueba.Id == pruebaSeleccionada) elegida = prueba;
                Caja(R(tarjetaX + 4, 778, anchoTarjeta - 8, 53), tinta);
                GUI.Label(R(tarjetaX + 20, 779, anchoTarjeta - 40, 28), $"{prueba.Id} · {prueba.Nombre}", nombrePrueba);
                string estado = obtenida ? "Recogida" : prueba.Obligatoria ? "Pendiente · necesaria para extraer" : "Pendiente · opcional";
                GUI.Label(R(tarjetaX + 20, 805, anchoTarjeta - 40, 23), estado, obtenida ? contextoExpediente : textoExpediente);
            }

            string nota = elegida != null ? (Obtenida(elegida) ? elegida.Descripcion : "Pendiente por recolectar en el recorrido.") :
                nivelExpediente == nivel ? estadoJefe : null;
            if (!string.IsNullOrEmpty(nota))
            {
                Caja(R(664, 839, 915, 32), tinta);
                GUI.Label(R(671, 840, 900, 29), nota, nombrePrueba);
            }

            if (soloNivel)
                return Pulsado(BotonResultado(R(894, 875, 459, 35), "Continuar  ·  Tab / Esc", u, true));
            return Pulsado(GUI.Button(R(59, 827, 334, 67), GUIContent.none, GUIStyle.none));
        }

        private void PrepararExpediente(float u)
        {
            if (escenaExpediente != null && Mathf.Approximately(escalaExpediente, u)) return;
            escalaExpediente = u;
            contadorExpediente = EstiloResultado(27f, u, Color.white, FontStyle.BoldAndItalic);
            contadorExpediente.alignment = TextAnchor.MiddleRight;
            escenaExpediente = EstiloResultado(39f, u, Color.white, FontStyle.BoldAndItalic);
            contextoExpediente = EstiloResultado(22f, u, AzulResultado);
            textoExpediente = EstiloResultado(23f, u, Color.white, FontStyle.Normal);
            nombrePrueba = EstiloResultado(19f, u, Color.white, FontStyle.Bold);
            escenaExpediente.alignment = contextoExpediente.alignment =
                textoExpediente.alignment = nombrePrueba.alignment = TextAnchor.MiddleLeft;
        }

        private static void DibujarEscenario(Rect destino, int nivel)
        {
            var escena = imagenesExpediente ? imagenesExpediente.Escenario(nivel) : null;
            if (!escena) return;
            // Ventana ilustrada del panel derecho de las fichas, sin los textos del selector.
            Rect region = nivel == 1 ? new Rect(.672f, .544f, .293f, .245f) :
                nivel < 9 ? new Rect(.684f, .540f, .288f, .265f) : new Rect(.692f, .548f, .280f, .255f);
            DibujarRegion(destino, escena, region);
        }

        private static void DibujarRegion(Rect destino, Texture2D textura, Rect region)
        {
            float aspecto = region.width * textura.width / (region.height * textura.height);
            float deseado = destino.width / destino.height;
            if (aspecto > deseado)
            {
                float ancho = region.width * deseado / aspecto;
                region.x += (region.width - ancho) * .5f;
                region.width = ancho;
            }
            else
            {
                float alto = region.height * aspecto / deseado;
                region.y += (region.height - alto) * .5f;
                region.height = alto;
            }
            GUI.DrawTextureWithTexCoords(destino, textura, region);
        }

        private static void BrilloImagen(Rect imagen, float u)
        {
            Caja(imagen, new Color(.08f,.65f,1f,.11f));
            for (int i = 3; i >= 1; i--)
            {
                float borde = i*u;
                var luz = new Color(.12f,.78f,1f,i == 1 ? .95f : .18f);
                Caja(new Rect(imagen.x - borde, imagen.y - borde, imagen.width + 2*borde, u), luz);
                Caja(new Rect(imagen.x - borde, imagen.yMax + borde - u, imagen.width + 2*borde, u), luz);
                Caja(new Rect(imagen.x - borde, imagen.y, u, imagen.height), luz);
                Caja(new Rect(imagen.xMax + borde - u, imagen.y, u, imagen.height), luz);
            }
        }

        internal enum AccionPausa { Ninguna, Continuar, Reiniciar, Menu, Opciones }

        internal AccionPausa Pausa(string nombre, bool errorCarga, bool opciones = false)
        {
            const float ancho = 470f;
            float alto = opciones ? 399f : 345f;
            float u = Mathf.Min(Screen.width * .74f / ancho, Screen.height * .77f / alto);
            if (u <= 0f) return AccionPausa.Ninguna;
            PrepararResultado(u);
            Rect panel = new((Screen.width - ancho*u) / 2f, (Screen.height - alto*u) / 2f, ancho*u, alto*u);
            Rect R(float x, float y, float w, float h) => new(panel.x + x*u, panel.y + y*u, w*u, h*u);

            Caja(new Rect(0, 0, Screen.width, Screen.height), new Color(.01f,.025f,.06f,.46f));
            RecorteResultado(R(5, 8, ancho, alto), 29*u, new Color(.015f,.025f,.065f,.60f));
            BordeResultado(panel, 29*u, 2*u, FondoResultado);
            Caja(R(33, 6, 75, 3), AzulResultado);
            Caja(R(362, alto - 9, 75, 3), AzulResultado);
            GUI.Label(R(22, 14, 426, 39), nombre, nivelResultado);
            GUI.Label(R(22, 48, 426, 62), "En pausa", tituloResultado);

            if (BotonResultado(R(39, 119, 392, 51), "Continuar", u, true)) return AccionPausa.Continuar;
            if (BotonResultado(R(39, 181, 392, 48), "Reiniciar nivel", u)) return AccionPausa.Reiniciar;
            if (BotonResultado(R(39, 240, 392, 48), "Volver al menú", u)) return AccionPausa.Menu;
            if (opciones && BotonResultado(R(39, 299, 392, 45), "Más opciones", u)) return AccionPausa.Opciones;
            if (errorCarga)
                GUI.Label(R(22, alto - 43, 426, 27), "El menú no está disponible.", textoResultado);
            return AccionPausa.Ninguna;
        }

        internal enum AccionResultado { Ninguna, Avanzar, Menu, Reintentar, Expediente }

        private static readonly Color AzulResultado = new(.12f, .76f, 1f);
        private static readonly Color FondoResultado = new(.016f, .048f, .105f, .97f);
        private GUIStyle nivelResultado, tituloResultado, datoResultado, textoResultado, botonResultado, insigniaResultado;
        private float escalaResultado;
        private static readonly Dictionary<(int ancho, int alto, int corte), Texture2D> MascarasResultado = new();

        internal AccionResultado Resultado(int nivel, string nombre, int puntos, int golpes, float segundos, bool errorCarga,
            string motivoCaptura = null)
        {
            bool derrota = motivoCaptura != null;
            bool final = !derrota && nivel == RutaCampana.TotalNiveles;
            Color acento = derrota ? new Color(1f, .35f, .29f) : AzulResultado;
            float ancho = 780f;
            float alto = final ? 580f : derrota ? 536f : 504f;
            float u = Mathf.Min(Screen.width * .74f / ancho, Screen.height * .78f / alto);
            if (u <= 0f) return AccionResultado.Ninguna;
            PrepararResultado(u);

            Caja(new Rect(0, 0, Screen.width, Screen.height), new Color(.01f, .025f, .06f, .32f));
            Rect panel = new((Screen.width - ancho*u) / 2f, (Screen.height - alto*u) / 2f, ancho*u, alto*u);
            Rect R(float x, float y, float w, float h) => new(panel.x + x*u, panel.y + y*u, w*u, h*u);
            RecorteResultado(R(4, 8, ancho, alto), 35*u, new Color(.015f, .025f, .065f, .62f));
            BordeResultado(panel, 35*u, 2*u, FondoResultado, acento);
            Caja(R(45, 6, 98, 3), acento);
            Caja(R(151, 6, 24, 3), new Color(.17f, .45f, .68f));
            Caja(R(605, alto - 9, 26, 3), new Color(.17f, .45f, .68f));
            Caja(R(639, alto - 9, 96, 3), acento);

            GUI.Label(R(24, 15, 732, 42), $"NIVEL {nivel}   ·   {nombre}", nivelResultado);
            Caja(R(153, 88, 170, 2), acento);
            Caja(R(457, 88, 170, 2), acento);
            var insignia = R(362, 62, 56, 56);
            RecorteResultado(insignia, 13*u, derrota ? acento : Oro);
            RecorteResultado(R(364, 64, 52, 52), 12*u, new Color(.12f, .10f, .06f));
            insigniaResultado.normal.textColor = derrota ? acento : Oro;
            GUI.Label(insignia, derrota ? "!" : "✓", insigniaResultado);
            GUI.Label(R(24, 123, 732, 64), derrota ? "Capturado" : final ? "Campaña completada" : "Extracción completada", tituloResultado);
            if (derrota)
                GUI.Label(R(30, 183, 720, 32), motivoCaptura, textoResultado);
            if (final)
            {
                GUI.Label(R(30, 186, 720, 28), "Expediente transmitido · La denuncia ha sido enviada", textoResultado);
                GUI.Label(R(30, 212, 720, 50), DatosExpedienteFinal.MensajeAmbientalFinal, textoResultado);
            }

            float y = final ? 270f : derrota ? 226f : 194f;
            int resultado = RutaCampana.PuntuacionConTiempo(nivel, puntos, segundos);
            int meta = RutaCampana.MetaDeTiempo(nivel);
            int penalizacion = RutaCampana.PenalizacionDeTiempo(nivel, segundos);
            TarjetaResultado(R(28, y, 232, 102), $"{resultado} %", "Puntuación", u);
            TarjetaResultado(R(274, y, 232, 102), golpes.ToString(), "Golpes", u);
            TarjetaResultado(R(520, y, 232, 102), $"{Mathf.FloorToInt(segundos)} s", "Tiempo", u);
            GUI.Label(R(28, y + 101, 724, 24), $"Meta {meta} s   ·   Penalización de tiempo: −{penalizacion} puntos", textoResultado);

            AccionResultado accion = AccionResultado.Ninguna;
            if (derrota)
            {
                if (BotonResultado(R(60, y + 125, 660, 61), "Reintentar", u, true, acento))
                    accion = AccionResultado.Reintentar;
                if (BotonResultado(R(230, y + 205, 320, 48), "Volver al menú", u))
                    accion = AccionResultado.Menu;
            }
            else
            {
                if (BotonResultado(R(60, y + 125, 660, 61), final ? "Ver créditos" : "Siguiente nivel", u, true))
                    accion = AccionResultado.Avanzar;
                float anchoSecundario = final ? 211f : 320f;
                if (BotonResultado(R(60, y + 205, anchoSecundario, 48), "Volver al menú", u))
                    accion = AccionResultado.Menu;
                if (BotonResultado(R(720 - anchoSecundario, y + 205, anchoSecundario, 48), "Reintentar", u))
                    accion = AccionResultado.Reintentar;
                if (final && BotonResultado(R(284, y + 205, 212, 48), "Expediente", u))
                    accion = AccionResultado.Expediente;
            }
            if (errorCarga)
                GUI.Label(R(30, alto - 43, 720, 28), "La escena seleccionada no está disponible.", textoResultado);
            return accion;
        }

        private void PrepararResultado(float u)
        {
            if (tituloResultado != null && Mathf.Approximately(escalaResultado, u)) return;
            escalaResultado = u;
            nivelResultado = EstiloResultado(19f, u, AzulResultado);
            tituloResultado = EstiloResultado(44f, u, Color.white, FontStyle.BoldAndItalic);
            datoResultado = EstiloResultado(42f, u, AzulResultado, FontStyle.BoldAndItalic);
            textoResultado = EstiloResultado(17f, u, Color.white, FontStyle.Normal);
            botonResultado = EstiloResultado(24f, u, Color.white, FontStyle.BoldAndItalic);
            insigniaResultado = EstiloResultado(36f, u, Oro);
        }

        private static GUIStyle EstiloResultado(float tamaño, float u, Color color, FontStyle fuente = FontStyle.Bold)
        {
            var estilo = new GUIStyle(GUIStyle.none)
            {
                alignment = TextAnchor.MiddleCenter,
                wordWrap = true,
                fontSize = Mathf.Max(1, Mathf.RoundToInt(tamaño*u)),
                fontStyle = fuente
            };
            estilo.normal.textColor = color;
            return estilo;
        }

        private void TarjetaResultado(Rect area, string dato, string nombre, float u)
        {
            BordeResultado(area, 11*u, u, new Color(.02f, .09f, .185f));
            GUI.Label(new Rect(area.x, area.y + 8*u, area.width, 56*u), dato, datoResultado);
            GUI.Label(new Rect(area.x, area.y + 64*u, area.width, 26*u), nombre, textoResultado);
        }

        private bool BotonResultado(Rect area, string nombre, float u, bool principal = false, Color? acento = null)
        {
            bool resaltado = GUI.enabled && area.Contains(Event.current.mousePosition);
            Color fondo = resaltado ? new Color(.08f, .40f, .66f) :
                principal ? new Color(.025f, .25f, .54f) : new Color(.028f, .10f, .21f);
            BordeResultado(area, 13*u, (principal ? 2f : 1f)*u, fondo, acento);
            GUI.Label(area, nombre, botonResultado);
            return GUI.Button(area, GUIContent.none, GUIStyle.none);
        }

        private void BordeResultado(Rect area, float esquina, float borde, Color fondo, Color? acento = null)
        {
            RecorteResultado(area, esquina, acento ?? AzulResultado);
            RecorteResultado(new Rect(area.x + borde, area.y + borde, area.width - 2*borde, area.height - 2*borde),
                esquina - borde, fondo);
        }

        private void RecorteResultado(Rect area, float esquina, Color color)
        {
            if (Event.current.type != EventType.Repaint) return;

            // La máscara se calcula a la escala del diseño para reutilizarla al cambiar de resolución.
            int ancho = Mathf.RoundToInt(area.width / escalaResultado);
            int alto = Mathf.RoundToInt(area.height / escalaResultado);
            int corte = Mathf.RoundToInt(esquina / escalaResultado);
            var clave = (ancho, alto, corte);
            if (!MascarasResultado.TryGetValue(clave, out var mascara) || !mascara)
            {
                mascara = new Texture2D(ancho, alto, TextureFormat.RGBA32, false)
                {
                    hideFlags = HideFlags.HideAndDontSave,
                    filterMode = FilterMode.Bilinear,
                    wrapMode = TextureWrapMode.Clamp
                };
                var pixeles = new Color32[ancho * alto];
                float corteCorto = corte * .53f;
                for (int y = 0; y < alto; y++)
                for (int x = 0; x < ancho; x++)
                {
                    float izquierda = x + .5f;
                    float derecha = ancho - izquierda;
                    float abajo = y + .5f;
                    float arriba = alto - abajo;
                    float diagonal = Mathf.Min(
                        Mathf.Min(izquierda + arriba - corte, derecha + abajo - corte),
                        Mathf.Min(derecha + arriba - corteCorto, izquierda + abajo - corteCorto));
                    byte alpha = (byte)Mathf.RoundToInt(255f * Mathf.Clamp01(.5f + diagonal * .7071f));
                    pixeles[y * ancho + x] = new Color32(255, 255, 255, alpha);
                }
                mascara.SetPixels32(pixeles);
                mascara.Apply(false, true);
                MascarasResultado[clave] = mascara;
            }

            Color anterior = GUI.color;
            GUI.color = color;
            GUI.DrawTexture(area, mascara);
            GUI.color = anterior;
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
