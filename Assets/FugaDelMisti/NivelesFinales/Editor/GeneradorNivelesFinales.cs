using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;

namespace FugaDelMisti.NivelesFinales.Editor
{
    [InitializeOnLoad]
    public static class GeneradorNivelesFinales
    {
        private const string Raiz = "Assets/FugaDelMisti/NivelesFinales";
        private const string CarpetaEscenas = RutaCampana.CarpetaNiveles;
        private const string CarpetaMateriales = Raiz + "/Materiales";
        private const string RutaModelos = "Assets/FugaDelMisti/Arte/Modelos/";
        private const string RutaPanoramas = "Assets/FugaDelMisti/DireccionArte/Panoramas/";

        private const string Escena10 = CarpetaEscenas + "/BordeMistiII.unity";
        private const string Escena11 = CarpetaEscenas + "/LaHuidaI.unity";
        private const string Escena12 = CarpetaEscenas + "/LaHuidaII.unity";

        static GeneradorNivelesFinales()
        {
            EditorApplication.delayCall += () =>
            {
                if (Application.isBatchMode || EditorApplication.isPlayingOrWillChangePlaymode)
                    return;
                if (!AssetDatabase.LoadAssetAtPath<SceneAsset>(Escena10)
                    || !AssetDatabase.LoadAssetAtPath<SceneAsset>(Escena11)
                    || !AssetDatabase.LoadAssetAtPath<SceneAsset>(Escena12))
                {
                    GenerarFaltantesSilencioso();
                }
            };
        }

        private static void GenerarFaltantesSilencioso()
        {
            var activa = SceneManager.GetActiveScene();
            if (activa.isDirty)
            {
                Debug.LogWarning("[Fuga del Misti] Tienes cambios sin guardar en la escena actual. Guarda y usa el menú 'Fuga del Misti > Niveles Finales (10-12) > Generar y registrar niveles 10, 11 y 12'.");
                return;
            }
            string previa = activa.path;
            AsegurarCarpeta(CarpetaEscenas);
            AsegurarCarpeta(CarpetaMateriales);
            if (!AssetDatabase.LoadAssetAtPath<SceneAsset>(Escena10)) GenerarNivel10();
            if (!AssetDatabase.LoadAssetAtPath<SceneAsset>(Escena11)) GenerarNivel11();
            if (!AssetDatabase.LoadAssetAtPath<SceneAsset>(Escena12)) GenerarNivel12();
            RegistrarEnBuildSettings();
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            if (!string.IsNullOrEmpty(previa))
                EditorSceneManager.OpenScene(previa);
            Debug.Log("[Fuga del Misti] Escenas de los niveles 10, 11 y 12 generadas y registradas en Build Settings.");
        }

        [MenuItem("Fuga del Misti/Niveles Finales (10-12)/Generar y registrar niveles 10, 11 y 12")]
        public static void GenerarTodos()
        {
            if (!Application.isBatchMode)
            {
                if (EditorApplication.isPlayingOrWillChangePlaymode || !EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
                    return;
            }

            AsegurarCarpeta(CarpetaEscenas);
            AsegurarCarpeta(CarpetaMateriales);

            GenerarNivel10();
            GenerarNivel11();
            GenerarNivel12();
            RegistrarEnBuildSettings();

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            if (!Application.isBatchMode)
                EditorSceneManager.OpenScene(Escena10);

            Debug.Log("[Fuga del Misti] Niveles finales 10, 11 y 12 generados y registrados correctamente.");
        }

        [MenuItem("Fuga del Misti/Niveles Finales (10-12)/Abrir Nivel 10 · Borde del Misti II")]
        public static void AbrirNivel10() => AbrirORegenerar(Escena10, GenerarNivel10);

        [MenuItem("Fuga del Misti/Niveles Finales (10-12)/Abrir Nivel 11 · La Huida I")]
        public static void AbrirNivel11() => AbrirORegenerar(Escena11, GenerarNivel11);

        [MenuItem("Fuga del Misti/Niveles Finales (10-12)/Abrir Nivel 12 · La Huida II")]
        public static void AbrirNivel12() => AbrirORegenerar(Escena12, GenerarNivel12);

        private static void AbrirORegenerar(string ruta, Action generador)
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode || !EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
                return;
            if (!AssetDatabase.LoadAssetAtPath<SceneAsset>(ruta))
            {
                AsegurarCarpeta(CarpetaEscenas);
                AsegurarCarpeta(CarpetaMateriales);
                generador();
                RegistrarEnBuildSettings();
                AssetDatabase.SaveAssets();
            }
            EditorSceneManager.OpenScene(ruta);
        }

        private static void RegistrarEnBuildSettings()
        {
            // Las escenas nuevas necesitan un GUID antes de registrarse en la compilación.
            AssetDatabase.Refresh(ImportAssetOptions.ForceSynchronousImport);
            var lista = EditorBuildSettings.scenes.ToList();
            foreach (string ruta in new[] { Escena10, Escena11, Escena12 })
            {
                var existente = lista.Find(s => s.path == ruta);
                if (existente == null)
                    lista.Add(new EditorBuildSettingsScene(ruta, true));
                else if (!existente.enabled || existente.guid != AssetDatabase.GUIDFromAssetPath(ruta))
                    lista[lista.IndexOf(existente)] = new EditorBuildSettingsScene(ruta, true);
            }
            EditorBuildSettings.scenes = lista.ToArray();
        }

        // =================== NIVEL 10: BORDE DEL MISTI II ===================
        public static void GenerarNivel10()
        {
            Scene escena = CrearEscenaBase(
                new Color(0.54f, 0.43f, 0.44f),
                new Color(0.48f, 0.52f, 0.58f),
                new Color(1.0f, 0.91f, 0.79f),
                1.05f,
                new Vector3(35f, -24f, 0f));

            Material rocaAnden = Mat("AndenVolcanico", new Color(0.46f, 0.42f, 0.44f));
            Material mamposteria = MaterialConGrano("MamposteriaRuina", new Color(0.71f, 0.57f, 0.46f));
            Material sillar = MaterialConGrano("SillarDesgastado", new Color(0.82f, 0.72f, 0.62f));
            Material terracota = Mat("TerracotaMisti", new Color(0.62f, 0.27f, 0.20f));
            Material acero = Mat("AceroCorruptor", new Color(0.28f, 0.31f, 0.36f));
            Material alerta = Mat("AlertaAmbar", new Color(1.0f, 0.58f, 0.12f), true);
            Material oro = Mat("EvidenciaDorada", new Color(1.0f, 0.76f, 0.12f), true);
            Material azulBat = Mat("BateriaEnergia", new Color(0.14f, 0.72f, 0.96f), true);
            Material verdeExt = Mat("ExtraccionVerde", new Color(0.14f, 0.82f, 0.48f), true);
            Material vientoMat = Mat("RachaViento", new Color(0.88f, 0.92f, 0.96f), true);
            Material peligroRojo = Mat("PeligroRojo", new Color(0.95f, 0.22f, 0.18f), true);

            Transform fondo = new GameObject("Entorno Volcánico Misti").transform;
            var camara = CrearCamara(new Vector3(6f, 4.2f, -16f), 5.6f, new Color(0.76f, 0.54f, 0.48f));
            InstanciarModelo("Misti", fondo, new Vector3(44f, 5f, 34f), new Vector3(1.45f, 1.45f, 1.2f));
            CrearPanorama(fondo, camara, "Atardecer", 5f, 91f, 1.38f, -0.10f);
            CrearPlantaVolcanica(fondo, rocaAnden, acero, terracota, alerta);

            var jugador = CrearMensajero(new Vector3(0f, 0.08f, 0f), out Transform fxAtaque, out VisualPersonajeFinal visJugador);

            var ctrl = jugador.AddComponent<ControladorNivelFinal>();
            visJugador.juego = ctrl;
            ctrl.nivel = 10;
            ctrl.cameraRig = camara.transform;
            ctrl.camMinX = 5.5f;
            ctrl.camMaxX = 91f;
            ctrl.camMinY = 4.2f;
            ctrl.camMaxY = 18.5f;
            ctrl.camOffsetY = 2.7f;
            ctrl.limiteCaida = -6f;
            ctrl.efectoAtaque = fxAtaque;

            Transform curso = new GameObject("Recorrido Nivel 10").transform;

            // Edificios derruidos y cubiertas transitables
            CrearRuina("Taller derruido", curso, -4f, 9f, 0f, mamposteria, sillar, acero);
            CrearRuina("Cubierta de la fundición", curso, 9f, 21f, 2.4f, mamposteria, sillar, acero);
            CrearRuina("Pasaje entre muros rotos", curso, 20.5f, 31f, 4.0f, mamposteria, sillar, acero);
            CrearRuina("Torre del horno", curso, 31f, 36.2f, 5.5f, mamposteria, sillar, acero);

            PlataformaBiselada("Peldaño del primer ascenso", curso, new Vector3(8.15f, 0.5f, 0f),
                new Vector3(1.7f, 1f, 3.2f), sillar);

            // Pasarela intermedia
            PasarelaCompuesta("Pasarela andina", 36f, 39.8f, 6.8f, acero, curso);

            // Nave abierta al viento y balcón secundario para PR-016
            CrearRuina("Nave sin techo", curso, 39.5f, 52.5f, 8.2f, mamposteria, sillar, acero);
            PlataformaBiselada("Escalón al balcón", curso, new Vector3(40.2f, 9.25f, 0f), new Vector3(2.2f, 0.5f, 2.6f), sillar);
            PlataformaBiselada("Balcón del Memorando", curso, new Vector3(45.0f, 10.65f, 0f), new Vector3(6.4f, 0.55f, 2.8f), sillar);

            // Ascenso por los restos del complejo
            CrearRuina("Caseta de calderas derruida", curso, 53.8f, 58.2f, 9.7f, mamposteria, sillar, acero);
            CrearRuina("Restos del almacén", curso, 59.6f, 64.2f, 11.4f, mamposteria, sillar, acero);
            CrearRuina("Torre de vigilancia quebrada", curso, 65.5f, 70.6f, 13.0f, mamposteria, sillar, acero);
            CrearRuina("Ruinas del patio de despacho", curso, 71.8f, 94.0f, 14.5f, mamposteria, sillar, acero);

            // Decoración de contaminación arqueológica (barriles y tuberías)
            CrearBarril(curso, new Vector3(11.5f, 2.4f, 1.2f), acero, alerta);
            CrearBarril(curso, new Vector3(49.5f, 8.2f, 1.15f), acero, alerta);
            CrearBarril(curso, new Vector3(79.5f, 14.5f, 1.2f), acero, alerta);
            CrearBarril(curso, new Vector3(85.5f, 14.5f, 1.1f), acero, alerta);

            // Obstáculos
            var listaObs = new List<ObstaculoFinal>();
            listaObs.Add(CrearCajaEmpujable(curso, new Vector3(4.5f, 0.575f, 0f), 1.5f, 8.1f, terracota));
            listaObs.Add(CrearObstaculoBajo(curso, new Vector3(24.8f, 4.0f, 0f), 3.4f, acero, peligroRojo));

            // Coberturas contra el viento y Zonas de viento
            var cob1 = Caja("Muro cobertura viento 1", curso, new Vector3(43.5f, 9.2f, 0f), new Vector3(0.95f, 2.0f, 1.4f), sillar, false).AddComponent<BoxCollider>();
            cob1.isTrigger = true;
            Caja("Monolito cobertura 1", curso, new Vector3(43.5f, 9.2f, 1.15f), new Vector3(0.9f, 2.0f, 0.7f), rocaAnden, false);
            var cob2 = Caja("Muro cobertura viento 2", curso, new Vector3(48.2f, 9.2f, 0f), new Vector3(0.95f, 2.0f, 1.4f), sillar, false).AddComponent<BoxCollider>();
            cob2.isTrigger = true;
            Caja("Monolito cobertura 2", curso, new Vector3(48.2f, 9.2f, 1.15f), new Vector3(0.9f, 2.0f, 0.7f), rocaAnden, false);
            listaObs.Add(CrearZonaViento(curso, new Vector3(46.0f, 10.6f, 0f), new Vector3(10.5f, 5.2f, 3.0f), -2.55f, new[] { cob1, cob2 }, vientoMat));

            var cob3 = Caja("Muro cobertura cumbre", curso, new Vector3(76.0f, 15.5f, 0f), new Vector3(1.0f, 2.0f, 1.4f), sillar, false).AddComponent<BoxCollider>();
            cob3.isTrigger = true;
            Caja("Monolito cumbre", curso, new Vector3(76.0f, 15.5f, 1.15f), new Vector3(0.95f, 2.0f, 0.7f), rocaAnden, false);
            listaObs.Add(CrearZonaViento(curso, new Vector3(76.5f, 16.8f, 0f), new Vector3(8.5f, 5.0f, 3.0f), -2.75f, new[] { cob3 }, vientoMat));

            // Enemigos
            var listaEnemigos = new List<EnemigoFinal>
            {
                CrearGuardia(curso, new Vector3(14.5f, 2.4f, 0f), TipoEnemigo.GuardiaPatrullero, 2.2f, 1.9f, alerta),
                CrearDron(curso, new Vector3(46.2f, 12.1f, 0f), 2.5f, 2.1f, acero, alerta),
                CrearGuardia(curso, new Vector3(61.8f, 11.4f, 0f), TipoEnemigo.GuardiaEstatico, 0f, 0f, alerta),
                CrearDron(curso, new Vector3(77.2f, 16.6f, 0f), 2.4f, 2.2f, acero, alerta),
                CrearGuardia(curso, new Vector3(81.5f, 14.5f, 0f), TipoEnemigo.GuardiaPatrullero, 1.6f, 2.0f, alerta),
                CrearGuardia(curso, new Vector3(84.8f, 14.5f, 0f), TipoEnemigo.GuardiaPatrullero, 1.6f, 2.2f, alerta)
            };

            // Checkpoints
            var cps = new List<ColeccionableFinal>
            {
                CrearCheckpoint(curso, new Vector3(29.0f, 4.0f, 0f), azulBat),
                CrearCheckpoint(curso, new Vector3(51.4f, 8.2f, 0f), azulBat),
                CrearCheckpoint(curso, new Vector3(72.8f, 14.5f, 0f), azulBat)
            };

            // Baterías
            var bats = new List<ColeccionableFinal>
            {
                CrearBateria(curso, new Vector3(18.5f, 3.1f, 0f)),
                CrearBateria(curso, new Vector3(50.3f, 8.9f, 0f)),
                CrearBateria(curso, new Vector3(68.2f, 13.7f, 0f))
            };

            // Pruebas del Nivel 10
            var evs = new List<ColeccionableFinal>
            {
                CrearEvidencia(curso, "PR-016", new Vector3(45.2f, 11.55f, 0f), "GuiaTransporte", oro),
                CrearEvidencia(curso, "PR-017", new Vector3(87.0f, 15.35f, 0f), "Fotografia", oro)
            };

            ctrl.extraccion = CrearExtraccion(curso, new Vector3(91.0f, 14.5f, 0f), verdeExt);
            Transform salida = ctrl.extraccion.transform;
            foreach (float x in new[] { -1.15f, 1.15f })
            {
                Caja("Jamba de salida", salida, new Vector3(x, 1.24f, 0.5f),
                    new Vector3(0.26f, 2.48f, 0.45f), acero, false);
                Caja("Luz de salida", salida, new Vector3(x, 1.24f, 0.24f),
                    new Vector3(0.08f, 1.85f, 0.05f), verdeExt, false);
            }
            Caja("Dintel de salida", salida, new Vector3(0f, 2.48f, 0.5f),
                new Vector3(2.56f, 0.26f, 0.45f), acero, false);
            ctrl.evidencias = evs.ToArray();
            ctrl.baterias = bats.ToArray();
            ctrl.checkpoints = cps.ToArray();
            ctrl.enemigos = listaEnemigos.ToArray();
            ctrl.obstaculos = listaObs.ToArray();

            if (!EditorSceneManager.SaveScene(escena, Escena10))
                throw new IOException("No se pudo guardar " + Escena10);
        }

        // =================== NIVEL 11: LA HUIDA I ===================
        public static void GenerarNivel11()
        {
            Scene escena = CrearEscenaBase(
                new Color(0.08f, 0.11f, 0.14f),
                new Color(0.45f, 0.50f, 0.58f),
                new Color(0.86f, 0.90f, 1.0f),
                0.92f,
                new Vector3(42f, -25f, 0f));

            Material acero = MaterialConGrano("AceroOperaciones", new Color(0.25f, 0.28f, 0.33f));
            Material concreto = Mat("ConcretoBunker", new Color(0.36f, 0.38f, 0.42f));
            Material metalOscuro = Mat("MetalOscuro", new Color(0.16f, 0.18f, 0.22f));
            Material alerta = Mat("AlertaOperaciones", new Color(1.0f, 0.56f, 0.12f), true);
            Material peligroRojo = Mat("LaserRojo", new Color(0.95f, 0.18f, 0.18f), true);
            Material oro = Mat("EvidenciaDigital", new Color(1.0f, 0.78f, 0.14f), true);
            Material azulBat = Mat("BateriaOperaciones", new Color(0.14f, 0.72f, 0.96f), true);
            Material verdeExt = Mat("ExtraccionOperaciones", new Color(0.14f, 0.82f, 0.48f), true);
            Material vaporMat = Mat("VaporBunker", new Color(0.84f, 0.88f, 0.90f));
            Material cianHolo = Mat("CianTerminal", new Color(0.15f, 0.88f, 0.95f), true);

            Transform fondo = new GameObject("Entorno Centro de Operaciones").transform;
            var camara = CrearCamara(new Vector3(6f, 3.8f, -16f), 5.35f, new Color(0.08f, 0.11f, 0.14f));
            CrearPanorama(fondo, camara, "Galeria", 6f, 83f, 1.15f, 0f);
            for (int i = -1; i < 32; i++)
            {
                float x = i * 3f;
                InstanciarModelo("GaleriaTuberias", fondo, new Vector3(x, 0f, 2.2f), Vector3.one);
                InstanciarModelo("Pasarela", fondo, new Vector3(x, -0.5f, 0f), Vector3.one);
            }
            foreach (float lx in new[] { 6f, 18f, 30f, 42f, 54f, 66f, 78f })
                CrearLuzPuntual(fondo, new Vector3(lx, 3.8f, 0.4f), new Color(1.0f, 0.68f, 0.32f), 8.5f, 2.2f);

            var jugador = CrearMensajero(new Vector3(0f, 0.08f, 0f), out Transform fxAtaque, out VisualPersonajeFinal visJugador);

            var ctrl = jugador.AddComponent<ControladorNivelFinal>();
            visJugador.juego = ctrl;
            ctrl.nivel = 11;
            ctrl.cameraRig = camara.transform;
            ctrl.camMinX = 6f;
            ctrl.camMaxX = 87.2f;
            ctrl.camMinY = 3.8f;
            ctrl.camMaxY = 6.5f;
            ctrl.camOffsetY = 2.5f;
            ctrl.limiteCaida = -5f;
            ctrl.efectoAtaque = fxAtaque;

            Transform curso = new GameObject("Recorrido Nivel 11").transform;

            // Suelo principal y paredes laterales
            CrearPiso("Suelo Operaciones", curso, -5f, 93f, 3.2f, concreto, alerta);
            CrearCimientosOperaciones(curso, acero, alerta);
            Caja("Pared izquierda", curso, new Vector3(-4.5f, 4f, 0f), new Vector3(1.5f, 9f, 3.4f), metalOscuro, true);

            // Plataformas en sector seguridad y arena del Líder
            PlataformaBiselada("Escalón acceso dron", curso, new Vector3(23.8f, 1.1f, 0f), new Vector3(2.2f, 0.4f, 2.4f), acero);
            PlataformaBiselada("Pasarela elevada seguridad", curso, new Vector3(31.0f, 2.45f, 0f), new Vector3(7.2f, 0.4f, 2.4f), acero);
            Caja("Muro blindado seguridad", curso, new Vector3(47.0f, 1.1f, 0f), new Vector3(4.2f, 2.2f, 3.0f), metalOscuro, true);

            // Plataformas tácticas en Arena del Líder (X: 58..78)
            PlataformaBiselada("Plataforma táctica izquierda", curso, new Vector3(62.0f, 1.7f, 0f), new Vector3(4.2f, 0.36f, 2.4f), acero);
            PlataformaBiselada("Plataforma táctica derecha", curso, new Vector3(73.5f, 1.7f, 0f), new Vector3(4.2f, 0.36f, 2.4f), acero);
            PlataformaBiselada("Puente central energía", curso, new Vector3(67.8f, 2.95f, 0f), new Vector3(3.2f, 0.32f, 2.2f), acero);

            // Compuerta de bóveda (se desbloquea al derrotar al Líder)
            var compuertaBoveda = CrearBarreraIndustrial("Compuerta de Bóveda (Bloqueada por Líder)", curso,
                new Vector3(78.6f, 2.1f, 0f), acero, peligroRojo);

            // Obstáculos
            var listaObs = new List<ObstaculoFinal>
            {
                CrearObstaculoBajo(curso, new Vector3(7.5f, 0f, 0f), 3.2f, metalOscuro, peligroRojo),
                CrearCompuertaMovil(curso, new Vector3(20.5f, 0f, 0f), 5.6f, 0.5f),
                CrearMaquinariaPesada(curso, new Vector3(26.5f, 0f, 0f), 4.6f, 0f, acero, alerta, peligroRojo),
                CrearMaquinariaPesada(curso, new Vector3(32.5f, 0f, 0f), 4.6f, 2.3f, acero, alerta, peligroRojo),
                CrearTuberiaVapor(curso, new Vector3(37.5f, 0f, 0f), 4.8f, 0.8f, vaporMat, alerta),
                CrearCajaEmpujable(curso, new Vector3(41.5f, 0.575f, 0f), 39.2f, 44.2f, alerta)
            };

            // Enemigos y Líder de Operaciones
            var listaEnemigos = new List<EnemigoFinal>
            {
                CrearGuardia(curso, new Vector3(12.5f, 0f, 0f), TipoEnemigo.GuardiaEstatico, 0f, 0f, alerta),
                CrearDron(curso, new Vector3(31.0f, 4.1f, 0f), 2.8f, 2.0f, acero, alerta),
                CrearGuardia(curso, new Vector3(51.0f, 0f, 0f), TipoEnemigo.GuardiaPatrullero, 1.5f, 2.0f, alerta),
                CrearGuardia(curso, new Vector3(54.2f, 0f, 0f), TipoEnemigo.GuardiaPatrullero, 1.5f, 2.3f, alerta)
            };

            var jefe = CrearJefeLider(curso, new Vector3(71.5f, 0f, 0f), "Líder de Operaciones", 5, false, 58.5f, 77.2f,
                metalOscuro, peligroRojo, oro, new[] { compuertaBoveda });
            listaEnemigos.Add(jefe);

            var cps = new List<ColeccionableFinal>
            {
                CrearCheckpoint(curso, new Vector3(56.8f, 0f, 0f), azulBat)
            };

            var bats = new List<ColeccionableFinal>
            {
                CrearBateria(curso, new Vector3(15.5f, 0.7f, 0f)),
                CrearBateria(curso, new Vector3(31.0f, 3.2f, 0f)),
                CrearBateria(curso, new Vector3(67.8f, 3.7f, 0f))
            };

            var evs = new List<ColeccionableFinal>
            {
                CrearArchivoOperaciones(curso, "PR-018", new Vector3(82.5f, 0.85f, 0f), metalOscuro, cianHolo, oro)
            };

            ctrl.extraccion = CrearExtraccion(curso, new Vector3(87.2f, 0f, 0f), verdeExt);
            ((BoxCollider)ctrl.extraccion.colisionador).size = new Vector3(3.4f, 3.1f, 2.4f);
            Transform marcoSalida = ctrl.extraccion.transform;
            foreach (float x in new[] { -1.52f, 1.52f })
            {
                Tubo("Marco de evacuación", marcoSalida, new Vector3(x, 0f, 0.55f),
                    new Vector3(x, 2.9f, 0.55f), 0.28f, acero);
                Tubo("Baliza de evacuación", marcoSalida, new Vector3(x, 0.4f, 0.32f),
                    new Vector3(x, 2.6f, 0.32f), 0.09f, verdeExt);
            }
            DibujarPerfil("Dintel de evacuación", marcoSalida, PerfilBiselado, new Vector3(0f, 2.92f, 0.55f),
                new Vector3(3.32f, 0.4f, 0.45f), acero);
            ctrl.evidencias = evs.ToArray();
            ctrl.baterias = bats.ToArray();
            ctrl.checkpoints = cps.ToArray();
            ctrl.enemigos = listaEnemigos.ToArray();
            ctrl.jefeNivel = jefe;
            ctrl.obstaculos = listaObs.ToArray();

            if (!EditorSceneManager.SaveScene(escena, Escena11))
                throw new IOException("No se pudo guardar " + Escena11);
        }

        // =================== NIVEL 12: LA HUIDA II ===================
        public static void GenerarNivel12()
        {
            Scene escena = CrearEscenaBase(
                new Color(0.05f, 0.07f, 0.12f),
                new Color(0.42f, 0.46f, 0.58f),
                new Color(0.92f, 0.86f, 0.96f),
                0.95f,
                new Vector3(38f, -28f, 0f));

            Material acero = MaterialConGrano("AceroViaducto", new Color(0.24f, 0.27f, 0.34f));
            Material asfalto = MaterialConGrano("ViaductoNocturno", new Color(0.18f, 0.19f, 0.24f));
            Material metalOscuro = Mat("BlindajeFinal", new Color(0.14f, 0.15f, 0.20f));
            Material alerta = Mat("AlertaFinal", new Color(1.0f, 0.52f, 0.10f), true);
            Material peligroRojo = Mat("AlarmaRoja", new Color(0.98f, 0.16f, 0.16f), true);
            Material oro = Mat("PruebaMaestra", new Color(1.0f, 0.80f, 0.14f), true);
            Material azulBat = Mat("BateriaFinal", new Color(0.14f, 0.72f, 0.96f), true);
            Material verdeExt = Mat("HelipuertoVerde", new Color(0.14f, 0.85f, 0.48f), true);
            Material vaporMat = Mat("VaporHuida", new Color(0.84f, 0.88f, 0.90f));
            Material vientoMat = Mat("VientoVolcanico", new Color(0.86f, 0.90f, 0.96f), true);

            Transform fondo = new GameObject("Entorno Nocturno Huida Final").transform;
            var camara = CrearCamara(new Vector3(6f, 3.8f, -16f), 5.5f, new Color(0.05f, 0.07f, 0.12f));
            InstanciarModelo("Misti", fondo, new Vector3(72f, 1.5f, 36f), new Vector3(1.5f, 1.5f, 1.2f));
            CrearPanorama(fondo, camara, "Noche", 6f, 110f, 1.32f, -0.10f);
            for (int i = -1; i < 29; i++)
            {
                float x = i * 3f;
                if (i != 6) // Dejar abierta la brecha en X = 17.5..20.5
                    InstanciarModelo("Pasarela", fondo, new Vector3(x, -0.5f, 0f), Vector3.one);
                if (i < 20)
                    InstanciarModelo("GaleriaTuberias", fondo, new Vector3(x, 0f, 2.3f), Vector3.one);
            }
            for (int x = 8; x <= 112; x += 14)
                CrearLuzPuntual(fondo, new Vector3(x, 4.1f, 0.5f), x < 58 ? new Color(1f, 0.26f, 0.20f) : new Color(0.35f, 0.65f, 1f), 9.5f, 2.0f);

            var jugador = CrearMensajero(new Vector3(0f, 0.08f, 0f), out Transform fxAtaque, out VisualPersonajeFinal visJugador);

            var ctrl = jugador.AddComponent<ControladorNivelFinal>();
            visJugador.juego = ctrl;
            ctrl.nivel = 12;
            ctrl.cameraRig = camara.transform;
            ctrl.camMinX = 6f;
            ctrl.camMaxX = 110.5f;
            ctrl.camMinY = 3.8f;
            ctrl.camMaxY = 8.0f;
            ctrl.camOffsetY = 2.5f;
            ctrl.limiteCaida = -5.5f;
            ctrl.efectoAtaque = fxAtaque;

            Transform curso = new GameObject("Recorrido Nivel 12").transform;

            // Tramo 1: Persecución con brecha (0..17.5 y 20.5..59)
            CrearPiso("Suelo persecución A", curso, -4.5f, 17.5f, 3.2f, asfalto, alerta);
            CrearPiso("Suelo persecución B", curso, 20.5f, 59f, 3.2f, asfalto, alerta);
            Caja("Barrera contención persecución", curso, new Vector3(58.5f, 3.8f, 0f), new Vector3(0.9f, 1.5f, 3.0f), acero, false);

            // Tramo 2: Arena de combate final (59..87)
            CrearPiso("Suelo arena final", curso, 59f, 87f, 3.4f, asfalto, azulBat);
            CrearEstructuraViaducto(curso, -4.5f, 17.5f, -0.5f, acero);
            CrearEstructuraViaducto(curso, 20.5f, 87f, -0.5f, acero);
            CrearEstructuraViaducto(curso, 87f, 97f, -0.1f, acero);
            CrearEstructuraViaducto(curso, 100f, 117f, -0.1f, acero);
            PlataformaBiselada("Plataforma final izquierda", curso, new Vector3(65.5f, 1.75f, 0f), new Vector3(4.2f, 0.36f, 2.4f), acero);
            PlataformaBiselada("Plataforma final derecha", curso, new Vector3(80.5f, 1.75f, 0f), new Vector3(4.2f, 0.36f, 2.4f), acero);
            PlataformaBiselada("Plataforma central energía", curso, new Vector3(73.0f, 3.0f, 0f), new Vector3(3.4f, 0.32f, 2.2f), acero);

            // Barrera que bloquea salida hasta derrotar al Líder final
            var barreraHelipuerto = CrearBarreraIndustrial("Barrera Helipuerto (Bloqueada por Líder)", curso,
                new Vector3(86.5f, 2.1f, 0f), acero, peligroRojo);

            // Tramo 3: Puente de viento y Helipuerto de Extracción (87..116)
            PlataformaBiselada("Puente final", curso, new Vector3(92.0f, 0.35f, 0f), new Vector3(10.0f, 0.9f, 3.0f), acero);
            PlataformaBiselada("Helipuerto de Extracción", curso, new Vector3(108.5f, 0.45f, 0f), new Vector3(17.0f, 1.1f, 3.8f), asfalto);
            foreach (float x in new[] { 109.6f, 111.4f })
                Caja("Lateral señal H", curso, new Vector3(x, 1.02f, 0f),
                    new Vector3(0.24f, 0.04f, 2.8f), verdeExt, false);
            Caja("Travesaño señal H", curso, new Vector3(110.5f, 1.02f, 0f),
                new Vector3(1.8f, 0.04f, 0.24f), verdeExt, false);

            // Obstáculos
            var listaObs = new List<ObstaculoFinal>
            {
                CrearPerseguidor(curso, new Vector3(-7.0f, 1.35f, 0f), 3.0f, 58.5f, 3.65f, metalOscuro, peligroRojo),
                CrearObstaculoBajo(curso, new Vector3(12.0f, 0f, 0f), 3.2f, metalOscuro, peligroRojo),
                CrearTuberiaVapor(curso, new Vector3(27.0f, 0f, 0f), 4.5f, 0.4f, vaporMat, alerta),
                CrearCompuertaMovil(curso, new Vector3(38.5f, 0f, 0f), 5.4f, 1.1f),
                CrearMaquinariaPesada(curso, new Vector3(49.5f, 0f, 0f), 4.4f, 0.6f, acero, alerta, peligroRojo)
            };

            var cobFinal = Caja("Cobertura viento final", curso, new Vector3(92.5f, 1.75f, 0f), new Vector3(0.95f, 1.9f, 1.4f), acero, false).AddComponent<BoxCollider>();
            cobFinal.isTrigger = true;
            Caja("Escudo metálico puente", curso, new Vector3(92.5f, 1.75f, 1.15f), new Vector3(0.9f, 1.9f, 0.65f), metalOscuro, false);
            listaObs.Add(CrearZonaViento(curso, new Vector3(92.5f, 2.8f, 0f), new Vector3(8.5f, 4.5f, 3.0f), -2.5f, new[] { cobFinal }, vientoMat));

            // Enemigos y Jefe Final
            var listaEnemigos = new List<EnemigoFinal>
            {
                CrearGuardia(curso, new Vector3(32.5f, 0f, 0f), TipoEnemigo.GuardiaPatrullero, 1.8f, 2.1f, alerta),
                CrearDron(curso, new Vector3(44.5f, 2.2f, 0f), 2.4f, 2.2f, acero, alerta),
                CrearDron(curso, new Vector3(76.5f, 3.9f, 0f), 3.2f, 2.2f, acero, alerta)
            };

            var jefeFinal = CrearJefeLider(curso, new Vector3(79.0f, 0f, 0f), "Líder · Armadura Final", 7, true, 61.5f, 85.0f,
                metalOscuro, peligroRojo, oro, new[] { barreraHelipuerto });
            listaEnemigos.Add(jefeFinal);

            var cps = new List<ColeccionableFinal>
            {
                CrearCheckpoint(curso, new Vector3(59.8f, 0f, 0f), azulBat),
                CrearCheckpoint(curso, new Vector3(88.2f, 0.8f, 0f), azulBat)
            };

            var bats = new List<ColeccionableFinal>
            {
                CrearBateria(curso, new Vector3(22.8f, 0.7f, 0f)),
                CrearBateria(curso, new Vector3(54.2f, 0.7f, 0f)),
                CrearBateria(curso, new Vector3(73.0f, 3.7f, 0f)),
                CrearBateria(curso, new Vector3(102.0f, 1.7f, 0f))
            };

            var evs = new List<ColeccionableFinal>
            {
                CrearArchivoOperaciones(curso, "PR-019", new Vector3(105.2f, 1.85f, 0f), metalOscuro, oro, oro)
            };

            ctrl.extraccion = CrearExtraccion(curso, new Vector3(110.5f, 1.0f, 0f), verdeExt);
            ctrl.evidencias = evs.ToArray();
            ctrl.baterias = bats.ToArray();
            ctrl.checkpoints = cps.ToArray();
            ctrl.enemigos = listaEnemigos.ToArray();
            ctrl.jefeNivel = jefeFinal;
            ctrl.obstaculos = listaObs.ToArray();

            if (!EditorSceneManager.SaveScene(escena, Escena12))
                throw new IOException("No se pudo guardar " + Escena12);
        }

        // =================== FÁBRICAS DE OBJETOS Y ENTIDADES ===================
        private static Scene CrearEscenaBase(Color fondoCamara, Color luzAmbiente, Color colorSol, float intensidadSol, Vector3 rotSol)
        {
            Scene escena = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene);
            RenderSettings.ambientMode = AmbientMode.Flat;
            RenderSettings.ambientLight = luzAmbiente;
            RenderSettings.skybox = null;

            GameObject solObj = new GameObject("Sol", typeof(Light));
            solObj.transform.rotation = Quaternion.Euler(rotSol);
            Light sol = solObj.GetComponent<Light>();
            sol.type = LightType.Directional;
            sol.color = colorSol;
            sol.intensity = intensidadSol;
            sol.shadows = LightShadows.Soft;
            RenderSettings.sun = sol;

            Camera.main?.gameObject.SetActive(false);
            return escena;
        }

        private static Camera CrearCamara(Vector3 pos, float orthoSize, Color fondo)
        {
            GameObject camObj = new GameObject("Cámara lateral", typeof(Camera), typeof(AudioListener));
            camObj.tag = "MainCamera";
            camObj.transform.SetPositionAndRotation(pos, Quaternion.Euler(10f, 0f, 0f));
            Camera cam = camObj.GetComponent<Camera>();
            cam.orthographic = true;
            cam.orthographicSize = orthoSize;
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = fondo;
            return cam;
        }

        private static GameObject CrearMensajero(Vector3 pos, out Transform fxAtaque, out VisualPersonajeFinal visualOut)
        {
            GameObject player = new GameObject("El Mensajero");
            player.transform.position = pos;

            var cc = player.AddComponent<CharacterController>();
            cc.radius = 0.34f;
            cc.height = 1.58f;
            cc.center = new Vector3(0f, 0.79f, 0f);
            cc.stepOffset = 0.18f;
            cc.skinWidth = 0.04f;

            string ruta = RutaModelos + "Mensajero.fbx";
            var asset = AssetDatabase.LoadAssetAtPath<GameObject>(ruta);
            var modelo = (GameObject)PrefabUtility.InstantiatePrefab(asset, player.transform);
            modelo.transform.localPosition = Vector3.zero;

            var anim = modelo.GetComponent<Animation>() ?? modelo.AddComponent<Animation>();
            anim.playAutomatically = false;
            var visual = modelo.AddComponent<VisualPersonajeFinal>();
            visual.esGuardia = false;
            visual.animacion = anim;
            visualOut = visual;

            var nariz = modelo.GetComponentsInChildren<Renderer>().FirstOrDefault(r => r.name.StartsWith("Nariz"));
            if (nariz != null)
            {
                Vector3 frente = modelo.transform.InverseTransformPoint(nariz.bounds.center);
                visual.giroDerecha = 90f - Mathf.Atan2(frente.x, frente.z) * Mathf.Rad2Deg;
            }

            // Chorro visual del propulsor
            var llama = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            llama.name = "ChorroPropulsor";
            UnityEngine.Object.DestroyImmediate(llama.GetComponent<Collider>());
            llama.transform.SetParent(modelo.transform, false);
            llama.transform.localPosition = new Vector3(-0.22f, 0.45f, 0f);
            llama.transform.localScale = new Vector3(0.24f, 0.42f, 0.24f);
            llama.GetComponent<Renderer>().sharedMaterial = Mat("PropulsorLlama", new Color(0.25f, 0.85f, 1.0f), true);
            llama.SetActive(false);
            visual.efectoPropulsor = llama;

            // Efecto visual de ataque rápido (J)
            var slash = GameObject.CreatePrimitive(PrimitiveType.Cube);
            slash.name = "EfectoAtaque";
            UnityEngine.Object.DestroyImmediate(slash.GetComponent<Collider>());
            slash.transform.SetParent(player.transform, false);
            slash.transform.localPosition = new Vector3(1.05f, 0.92f, 0f);
            slash.transform.localScale = new Vector3(1.1f, 0.35f, 0.65f);
            slash.GetComponent<Renderer>().sharedMaterial = Mat("SlashDorado", new Color(1.0f, 0.85f, 0.25f), true);
            slash.SetActive(false);
            fxAtaque = slash.transform;

            return player;
        }

        private static void CrearRuina(string nombre, Transform curso, float inicio, float fin, float piso,
            Material muro, Material bordes, Material acero)
        {
            var ruina = new GameObject(nombre).transform;
            ruina.SetParent(curso, false);
            float ancho = fin - inicio;
            float centro = (inicio + fin) * 0.5f;
            ruina.localPosition = new Vector3(centro, piso, 0f);

            Caja("Colisión de cubierta", ruina, new Vector3(0f, -3.25f, 0f),
                new Vector3(ancho, 6.5f, 3.4f), bordes, true).GetComponent<Renderer>().enabled = false;
            DibujarPerfil("Cubierta fracturada", ruina, PerfilBiselado, new Vector3(0f, -0.24f, 0f),
                new Vector3(ancho, 0.48f, 3.4f), bordes);

            int vanos = Mathf.Max(2, Mathf.RoundToInt(ancho / 3.2f));
            float modulo = ancho / vanos;
            for (int i = 0; i <= vanos; i++)
            {
                float x = -ancho * 0.5f + i * modulo;
                float anchoMachon = Mathf.Min(0.8f, modulo * 0.38f);
                DibujarPerfil("Machón de mampostería", ruina, PerfilBiselado, new Vector3(x, -2.9f, -1.12f),
                    new Vector3(anchoMachon, 5.6f, 0.9f), i % 2 == 0 ? muro : bordes);
                if (i == vanos) continue;

                float alto = 1.7f + (i + Mathf.RoundToInt(inicio + 5f)) % 3 * 0.72f;
                DibujarPerfil("Muro con coronación derruida", ruina, PerfilDerruido,
                    new Vector3(x + modulo * 0.5f, alto * 0.5f - 0.10f, 1.1f),
                    new Vector3(modulo * 0.74f, alto, 0.43f), i % 2 == 0 ? muro : bordes);
                for (int fila = 0; fila < 3; fila++)
                {
                    float y = 0.16f + fila * 0.31f;
                    float desplazamiento = fila % 2 == 0 ? -0.10f : 0.08f;
                    for (int piedra = 0; piedra < 3; piedra++)
                    {
                        if ((piedra + fila + i) % 4 == 0) continue;
                        float piedraX = x + modulo * (0.30f + 0.19f * piedra + desplazamiento);
                        DibujarPerfil("Sillar expuesto", ruina, PerfilBiselado, new Vector3(piedraX, y, 0.86f),
                            new Vector3(modulo * 0.18f, 0.22f, 0.12f), (fila + piedra) % 2 == 0 ? bordes : muro);
                    }
                }
                if (i % 2 == 0)
                    Tubo("Viga expuesta", ruina, new Vector3(x + 0.35f, -0.52f, -1.42f),
                        new Vector3(x + modulo * 0.66f, -1.38f, -0.6f), 0.13f, acero);
            }
            DibujarPerfil("Fondo de nave derruida", ruina, PerfilDerruido, new Vector3(0f, -3.5f, 1.42f),
                new Vector3(ancho * 0.98f, 5.3f, 0.38f), muro);
        }

        private static void PasarelaCompuesta(string nombre, float xIni, float xFin, float topY, Material matCol, Transform padre)
        {
            float ancho = xFin - xIni;
            float centroX = (xIni + xFin) * 0.5f;
            int segs = Mathf.Max(1, Mathf.CeilToInt(ancho / 3f));
            for (int i = 0; i < segs; i++)
            {
                float x = xIni + (i + 0.5f) * ancho / segs;
                InstanciarModelo("Pasarela", padre, new Vector3(x, topY, 0f), new Vector3(ancho / segs / 3f, 1f, 1f));
            }
            Caja(nombre + " tablero", padre, new Vector3(centroX, topY - 0.17f, 0f),
                new Vector3(ancho, 0.34f, 2.75f), matCol, true);
        }

        private static EnemigoFinal CrearGuardia(Transform padre, Vector3 pos, TipoEnemigo tipo, float rango, float vel, Material matAlerta)
        {
            GameObject go = new GameObject(tipo == TipoEnemigo.GuardiaEstatico ? "Guardia estático" : "Guardia patrullero");
            go.transform.SetParent(padre, false);
            go.transform.position = pos;

            var col = go.AddComponent<BoxCollider>();
            col.isTrigger = true;
            col.center = new Vector3(0f, 0.76f, 0f);
            col.size = new Vector3(0.72f, 1.52f, 0.72f);

            string ruta = RutaModelos + "Guardia.fbx";
            var asset = AssetDatabase.LoadAssetAtPath<GameObject>(ruta);
            var modelo = (GameObject)PrefabUtility.InstantiatePrefab(asset, go.transform);
            modelo.transform.localPosition = Vector3.zero;

            var anim = modelo.GetComponent<Animation>() ?? modelo.AddComponent<Animation>();
            anim.playAutomatically = false;

            var vis = modelo.AddComponent<VisualPersonajeFinal>();
            vis.esGuardia = true;
            vis.animacion = anim;
            var nariz = modelo.GetComponentsInChildren<Renderer>().FirstOrDefault(r => r.name.StartsWith("Nariz"));
            if (nariz != null)
            {
                Vector3 frente = modelo.transform.InverseTransformPoint(nariz.bounds.center);
                vis.giroDerecha = 90f - Mathf.Atan2(frente.x, frente.z) * Mathf.Rad2Deg;
            }

            var baliza = Caja("Señal guardia", go.transform, new Vector3(0f, 1.82f, 0f), new Vector3(0.24f, 0.18f, 0.24f), matAlerta, false);

            var enemigo = go.AddComponent<EnemigoFinal>();
            enemigo.tipo = tipo;
            enemigo.nombreEnemigo = tipo == TipoEnemigo.GuardiaEstatico ? "Guardia estático" : "Guardia patrullero";
            enemigo.vidaMaxima = 1;
            enemigo.rangoPatrulla = rango;
            enemigo.velocidadPatrulla = vel;
            enemigo.colisionador = col;
            enemigo.indicadorAlerta = baliza.GetComponent<Renderer>();
            vis.enemigo = enemigo;

            return enemigo;
        }

        private static EnemigoFinal CrearDron(Transform padre, Vector3 pos, float rango, float vel, Material matCuerpo, Material matAlerta)
        {
            GameObject go = new GameObject("Dron de vigilancia");
            go.transform.SetParent(padre, false);
            go.transform.position = pos;

            var col = go.AddComponent<BoxCollider>();
            col.isTrigger = true;
            col.size = new Vector3(0.95f, 0.72f, 0.95f);

            Caja("Chasis dron", go.transform, Vector3.zero, new Vector3(0.85f, 0.34f, 0.75f), matCuerpo, false);
            Caja("Rotor izq", go.transform, new Vector3(-0.48f, 0.22f, 0f), new Vector3(0.45f, 0.06f, 0.45f), matCuerpo, false);
            Caja("Rotor der", go.transform, new Vector3(0.48f, 0.22f, 0f), new Vector3(0.45f, 0.06f, 0.45f), matCuerpo, false);
            var ojo = Caja("Visor dron", go.transform, new Vector3(0f, -0.05f, -0.40f), new Vector3(0.32f, 0.18f, 0.12f), matAlerta, false);
            var luz = CrearLuzPuntual(go.transform, new Vector3(0f, -0.3f, 0f), new Color(1f, 0.45f, 0.12f), 3.6f, 1.4f);

            var enemigo = go.AddComponent<EnemigoFinal>();
            enemigo.tipo = TipoEnemigo.DronVigilancia;
            enemigo.nombreEnemigo = "Dron de vigilancia";
            enemigo.vidaMaxima = 1;
            enemigo.rangoPatrulla = rango;
            enemigo.velocidadPatrulla = vel;
            enemigo.colisionador = col;
            enemigo.indicadorAlerta = ojo.GetComponent<Renderer>();
            enemigo.luzAlerta = luz;
            return enemigo;
        }

        private static EnemigoFinal CrearJefeLider(Transform padre, Vector3 pos, string nombre, int vida, bool esFinal,
            float minX, float maxX, Material matArmadura, Material matVisor, Material matHombro, GameObject[] desbloquear)
        {
            GameObject go = new GameObject(nombre);
            go.transform.SetParent(padre, false);
            go.transform.position = pos;

            var col = go.AddComponent<BoxCollider>();
            col.isTrigger = true;
            col.center = new Vector3(0f, 1.05f, 0f);
            col.size = new Vector3(1.1f, 2.05f, 1.0f);

            string ruta = RutaModelos + "Guardia.fbx";
            var asset = AssetDatabase.LoadAssetAtPath<GameObject>(ruta);
            var modelo = (GameObject)PrefabUtility.InstantiatePrefab(asset, go.transform);
            modelo.transform.localPosition = Vector3.zero;
            modelo.transform.localScale = Vector3.one * (esFinal ? 1.42f : 1.32f);

            var anim = modelo.GetComponent<Animation>() ?? modelo.AddComponent<Animation>();
            anim.playAutomatically = false;
            var vis = modelo.AddComponent<VisualPersonajeFinal>();
            vis.esGuardia = true;
            vis.animacion = anim;
            var nariz = modelo.GetComponentsInChildren<Renderer>().FirstOrDefault(r => r.name.StartsWith("Nariz"));
            if (nariz != null)
            {
                Vector3 frente = modelo.transform.InverseTransformPoint(nariz.bounds.center);
                vis.giroDerecha = 90f - Mathf.Atan2(frente.x, frente.z) * Mathf.Rad2Deg;
            }

            // Hombreras y baliza distintiva del Líder
            Caja("Hombrera izq", go.transform, new Vector3(-0.48f, 1.62f, 0f), new Vector3(0.35f, 0.28f, 0.65f), matArmadura, false);
            Caja("Hombrera der", go.transform, new Vector3(0.48f, 1.62f, 0f), new Vector3(0.35f, 0.28f, 0.65f), matArmadura, false);
            var corona = Caja("Núcleo de mando", go.transform, new Vector3(0f, 2.38f, 0f), new Vector3(0.42f, 0.26f, 0.42f), matVisor, false);
            Caja("Emblema líder", go.transform, new Vector3(0f, 1.45f, -0.38f), new Vector3(0.45f, 0.22f, 0.12f), matHombro, false);
            var luz = CrearLuzPuntual(go.transform, new Vector3(0f, 2.2f, -0.5f), new Color(1f, 0.25f, 0.15f), 5.5f, 2.0f);

            var enemigo = go.AddComponent<EnemigoFinal>();
            enemigo.tipo = TipoEnemigo.JefeLider;
            enemigo.nombreEnemigo = nombre;
            enemigo.vidaMaxima = vida;
            enemigo.esJefeFinal = esFinal;
            enemigo.arenaMinX = minX;
            enemigo.arenaMaxX = maxX;
            enemigo.colisionador = col;
            enemigo.indicadorAlerta = corona.GetComponent<Renderer>();
            enemigo.luzAlerta = luz;
            enemigo.desbloquearAlDerrotar = desbloquear;
            vis.enemigo = enemigo;

            if (esFinal)
            {
                var onda = GameObject.CreatePrimitive(PrimitiveType.Cube);
                onda.name = "OndaSísmicaJefe";
                onda.transform.SetParent(padre, false);
                onda.transform.position = pos + Vector3.up * 0.18f;
                onda.transform.localScale = new Vector3(2.2f, 0.28f, 1.8f);
                onda.GetComponent<Renderer>().sharedMaterial = matVisor;
                var ondaCol = onda.GetComponent<BoxCollider>();
                ondaCol.isTrigger = true;
                onda.SetActive(false);
                enemigo.zonaOndaSismica = onda.transform;
                enemigo.colisionadorOnda = ondaCol;
            }

            return enemigo;
        }

        private static ObstaculoFinal CrearObstaculoBajo(Transform padre, Vector3 pos, float ancho, Material matMarco, Material matPeligro)
        {
            GameObject go = new GameObject("Obstáculo bajo (Deslizar Ctrl/C)");
            go.transform.SetParent(padre, false);
            go.transform.position = pos;

            // Viga superior sólida desde Y+0.92 hasta Y+2.30 (bloquea de pie 1.58m, deja pasar deslizando 0.76m)
            Caja("Viga bloqueadora", go.transform, new Vector3(0f, 1.62f, 0f),
                new Vector3(ancho, 1.40f, 2.6f), matMarco, true).GetComponent<Renderer>().enabled = false;
            for (int i = 0; i < 3; i++)
            {
                float y = 1.15f + i * 0.45f;
                Tubo("Conducto horizontal", go.transform, new Vector3(-ancho * 0.5f, y, -1.08f),
                    new Vector3(ancho * 0.5f, y, -1.08f), 0.45f, matMarco);
            }
            Tubo("Aviso de altura", go.transform, new Vector3(-ancho * 0.5f, 0.96f, -1.33f),
                new Vector3(ancho * 0.5f, 0.96f, -1.33f), 0.10f, matPeligro);
            foreach (float extremo in new[] { -0.45f, 0.45f })
            {
                float x = ancho * extremo;
                Tubo("Apoyo de conductos", go.transform, new Vector3(x, 0f, 1.35f),
                    new Vector3(x, 2.3f, 1.35f), 0.30f, matMarco);
                Tubo("Abrazadera frontal", go.transform, new Vector3(x, 0.93f, -1.33f),
                    new Vector3(x, 2.28f, -1.33f), 0.18f, matMarco);
            }

            var obs = go.AddComponent<ObstaculoFinal>();
            obs.tipo = TipoObstaculo.ObstaculoBajo;
            return obs;
        }

        private static ObstaculoFinal CrearCajaEmpujable(Transform padre, Vector3 pos, float minX, float maxX, Material matCaja)
        {
            GameObject go = new GameObject("Caja empujable (K)");
            go.transform.SetParent(padre, false);
            go.transform.position = pos;

            var col = go.AddComponent<BoxCollider>();
            col.size = new Vector3(1.28f, 1.15f, 1.5f);

            Material herrajes = Mat("HerrajesIndustriales", new Color(0.26f, 0.31f, 0.34f));
            Caja("Cuerpo de la caja", go.transform, Vector3.zero, new Vector3(1.22f, 1.05f, 1.42f), matCaja, false);
            for (int i = -1; i <= 1; i++)
                Caja("Panel estriado", go.transform, new Vector3(0f, i * 0.27f, -0.72f),
                    new Vector3(1.15f, 0.18f, 0.05f), matCaja, false);
            foreach (float x in new[] { -0.43f, 0.43f })
                for (int lado = -1; lado <= 1; lado += 2)
                    Tubo("Refuerzo de la caja", go.transform, new Vector3(x, -0.51f, lado * 0.73f),
                        new Vector3(x, 0.51f, lado * 0.73f), 0.11f, herrajes);
            Caja("Placa de arrastre", go.transform, new Vector3(0f, 0f, -0.76f),
                new Vector3(0.34f, 0.19f, 0.06f), herrajes, false);

            var obs = go.AddComponent<ObstaculoFinal>();
            obs.tipo = TipoObstaculo.ObjetoEmpujable;
            obs.colisionadorCaja = col;
            obs.limiteMinX = minX;
            obs.limiteMaxX = maxX;
            return obs;
        }

        private static ObstaculoFinal CrearCompuertaMovil(Transform padre, Vector3 pos, float ciclo, float desfase)
        {
            GameObject go = new GameObject("Compuerta temporizada");
            go.transform.SetParent(padre, false);
            go.transform.position = pos;
            InstanciarModelo("MarcoCompuerta", go.transform, Vector3.zero, Vector3.one);

            var hoja = new GameObject("Hoja móvil");
            hoja.transform.SetParent(go.transform, false);
            InstanciarModelo("HojaCompuerta", hoja.transform, Vector3.zero, Vector3.one);
            var col = hoja.AddComponent<BoxCollider>();
            col.center = new Vector3(0f, 1.4f, 0f);
            col.size = new Vector3(0.46f, 2.8f, 2.1f);

            var obs = go.AddComponent<ObstaculoFinal>();
            obs.tipo = TipoObstaculo.CompuertaMovil;
            obs.parteMovil = hoja.transform;
            obs.ciclo = ciclo;
            obs.desfase = desfase;
            obs.alturaRecorrido = 3.0f;
            return obs;
        }

        private static ObstaculoFinal CrearTuberiaVapor(Transform padre, Vector3 pos, float ciclo, float desfase, Material matVapor, Material matAviso)
        {
            GameObject go = new GameObject("Estación de vapor");
            go.transform.SetParent(padre, false);
            go.transform.position = pos;
            InstanciarModelo("ValvulaVapor", go.transform, Vector3.zero, Vector3.one);

            var aviso = Caja("Señal de vapor", go.transform, new Vector3(0f, 2.3f, 1.5f), new Vector3(0.55f, 0.55f, 0.14f), matAviso, false).GetComponent<Renderer>();
            var chorro = new GameObject("Chorro de vapor").transform;
            chorro.SetParent(go.transform, false);
            for (int i = 0; i < 6; i++)
            {
                var nube = GameObject.CreatePrimitive(PrimitiveType.Sphere);
                UnityEngine.Object.DestroyImmediate(nube.GetComponent<Collider>());
                nube.transform.SetParent(chorro, false);
                nube.transform.localPosition = new Vector3(Mathf.Sin(i) * 0.12f, 0.34f + i * 0.39f, 0f);
                nube.transform.localScale = new Vector3(0.35f + i * 0.11f, 0.68f, 0.45f);
                nube.GetComponent<Renderer>().sharedMaterial = matVapor;
            }

            var col = go.AddComponent<BoxCollider>();
            col.isTrigger = true;
            col.center = new Vector3(0f, 1.3f, 0f);
            col.size = new Vector3(0.95f, 2.6f, 1.8f);

            var obs = go.AddComponent<ObstaculoFinal>();
            obs.tipo = TipoObstaculo.TuberiaVapor;
            obs.parteMovil = chorro;
            obs.avisoRenderer = aviso;
            obs.zonaDanio = col;
            obs.ciclo = ciclo;
            obs.desfase = desfase;
            return obs;
        }

        private static ObstaculoFinal CrearMaquinariaPesada(Transform padre, Vector3 pos, float ciclo, float desfase,
            Material matAcero, Material matAviso, Material matPeligro)
        {
            GameObject go = new GameObject("Maquinaria pesada (Prensa)");
            go.transform.SetParent(padre, false);
            go.transform.position = pos;

            Material hierro = MaterialConGrano("HierroForjadoFinal", new Color(0.38f, 0.42f, 0.44f));
            DibujarPerfil("Cabezal de fundición", go.transform, PerfilBiselado, new Vector3(0f, 4.3f, 0.4f),
                new Vector3(2.32f, 0.72f, 2.2f), hierro);
            foreach (float x in new[] { -0.88f, 0.88f })
            {
                Tubo("Columna guía de prensa", go.transform, new Vector3(x, 0.1f, 1.01f),
                    new Vector3(x, 4.3f, 1.01f), 0.24f, matAcero);
                Tubo("Camisa hidráulica", go.transform, new Vector3(x, 2.23f, 0.91f),
                    new Vector3(x, 3.9f, 0.91f), 0.42f, hierro);
            }
            var aviso = Caja("Baliza prensa", go.transform, new Vector3(0f, 3.85f, -0.55f), new Vector3(0.65f, 0.30f, 0.16f), matAviso, false).GetComponent<Renderer>();

            var piston = new GameObject("Pistón móvil");
            piston.transform.SetParent(go.transform, false);
            piston.transform.localPosition = Vector3.up * 2.7f;
            Tubo("Émbolo móvil", piston.transform, new Vector3(0f, 0.26f, 0f),
                new Vector3(0f, 1.64f, 0f), 0.77f, hierro);
            foreach (float y in new[] { 0.57f, 0.91f, 1.25f })
                Tubo("Aro de sellado", piston.transform, new Vector3(0f, y, 0f),
                    new Vector3(0f, y + 0.10f, 0f), 0.86f, matAcero);
            DibujarPerfil("Zapata de impacto", piston.transform, PerfilBiselado, new Vector3(0f, 0.22f, 0f),
                new Vector3(1.46f, 0.44f, 1.56f), hierro);
            Tubo("Banda de peligro de la zapata", piston.transform, new Vector3(-0.62f, 0.14f, -0.8f),
                new Vector3(0.62f, 0.14f, -0.8f), 0.08f, matPeligro);
            var col = piston.AddComponent<BoxCollider>();
            col.isTrigger = true;
            col.center = new Vector3(0f, 0.85f, 0f);
            col.size = new Vector3(1.36f, 1.6f, 1.5f);

            var obs = go.AddComponent<ObstaculoFinal>();
            obs.tipo = TipoObstaculo.MaquinariaPesada;
            obs.parteMovil = piston.transform;
            obs.avisoRenderer = aviso;
            obs.zonaDanio = col;
            obs.ciclo = ciclo;
            obs.desfase = desfase;
            obs.alturaRecorrido = 2.75f;
            return obs;
        }

        private static ObstaculoFinal CrearZonaViento(Transform padre, Vector3 centro, Vector3 tamano, float empujeX, Collider[] coberturas, Material matViento)
        {
            GameObject go = new GameObject("Zona de viento fuerte");
            go.transform.SetParent(padre, false);
            go.transform.position = centro;

            var col = go.AddComponent<BoxCollider>();
            col.isTrigger = true;
            col.size = tamano;

            var rachas = new List<Transform>();
            for (int i = 0; i < 8; i++)
            {
                var racha = Caja("Racha viento " + i, go.transform,
                    new Vector3(-3.0f + i * 0.9f, -1.6f + (i % 4) * 0.95f, -0.5f + (i % 2) * 0.8f),
                    new Vector3(1.4f, 0.06f, 0.06f), matViento, false);
                rachas.Add(racha.transform);
            }

            var obs = go.AddComponent<ObstaculoFinal>();
            obs.tipo = TipoObstaculo.ZonaViento;
            obs.zonaDanio = col;
            obs.empujeVientoX = empujeX;
            obs.coberturasViento = coberturas;
            obs.particulasViento = rachas.ToArray();
            return obs;
        }

        private static ObstaculoFinal CrearPerseguidor(Transform padre, Vector3 pos, float xAct, float xDesact, float vel, Material matCuerpo, Material matAlerta)
        {
            GameObject go = new GameObject("Perseguidor blindado (Alarma)");
            go.transform.SetParent(padre, false);
            go.transform.position = pos;

            var col = go.AddComponent<BoxCollider>();
            col.isTrigger = true;
            col.size = new Vector3(2.2f, 3.2f, 2.8f);

            Caja("Casco perseguidor", go.transform, Vector3.zero, new Vector3(2.0f, 2.6f, 2.2f), matCuerpo, false);
            Caja("Ariete frontal", go.transform, new Vector3(1.1f, -0.2f, 0f), new Vector3(0.4f, 1.8f, 2.0f), matAlerta, false);
            var rotor = Caja("Baliza rotatoria", go.transform, new Vector3(0f, 1.5f, 0f), new Vector3(0.75f, 0.35f, 0.75f), matAlerta, false);
            CrearLuzPuntual(go.transform, new Vector3(1.3f, 0.5f, 0f), new Color(1f, 0.16f, 0.12f), 9f, 3.2f);

            var obs = go.AddComponent<ObstaculoFinal>();
            obs.tipo = TipoObstaculo.PerseguidorHuida;
            obs.zonaDanio = col;
            obs.parteMovil = rotor.transform;
            obs.xActivacion = xAct;
            obs.xDesactivacion = xDesact;
            obs.velocidadPersecucion = vel;
            return obs;
        }

        private static ColeccionableFinal CrearCheckpoint(Transform padre, Vector3 pos, Material matAzul)
        {
            GameObject go = new GameObject("Checkpoint");
            go.transform.SetParent(padre, false);
            go.transform.position = pos;

            var col = go.AddComponent<BoxCollider>();
            col.isTrigger = true;
            col.center = new Vector3(0f, 1.1f, 0f);
            col.size = new Vector3(1.1f, 2.2f, 2.0f);

            Caja("Poste checkpoint", go.transform, new Vector3(0f, 0.85f, 1.1f), new Vector3(0.14f, 1.7f, 0.14f), matAzul, false);
            var ind = Caja("Baliza checkpoint", go.transform, new Vector3(0f, 1.8f, 1.1f), new Vector3(0.32f, 0.32f, 0.32f), matAzul, false).GetComponent<Renderer>();
            var luz = CrearLuzPuntual(go.transform, new Vector3(0f, 1.8f, 0.8f), new Color(0.25f, 0.65f, 0.95f), 4f, 1.4f);

            var cp = go.AddComponent<ColeccionableFinal>();
            cp.tipo = TipoColeccionable.Checkpoint;
            cp.colisionador = col;
            cp.indicadorRenderer = ind;
            cp.luzIndicadora = luz;
            return cp;
        }

        private static ColeccionableFinal CrearBateria(Transform padre, Vector3 pos)
        {
            GameObject go = new GameObject("Batería");
            go.transform.SetParent(padre, false);
            go.transform.position = pos;

            var col = go.AddComponent<BoxCollider>();
            col.isTrigger = true;
            col.size = new Vector3(0.75f, 0.95f, 0.75f);

            var vis = InstanciarModelo("Bateria", go.transform, Vector3.zero, Vector3.one);
            CrearLuzPuntual(go.transform, Vector3.zero, new Color(0.18f, 0.78f, 1f), 3.2f, 1.3f);

            var bat = go.AddComponent<ColeccionableFinal>();
            bat.tipo = TipoColeccionable.Bateria;
            bat.colisionador = col;
            bat.visual = vis;
            return bat;
        }

        private static ColeccionableFinal CrearEvidencia(Transform padre, string id, Vector3 pos, string nombreModelo, Material matOro)
        {
            GameObject go = new GameObject(id + " Evidencia");
            go.transform.SetParent(padre, false);
            go.transform.position = pos;

            var col = go.AddComponent<BoxCollider>();
            col.isTrigger = true;
            col.size = new Vector3(1.1f, 1.2f, 1.1f);

            var vis = InstanciarModelo(nombreModelo, go.transform, Vector3.zero, Vector3.one * 1.15f);
            if (vis && nombreModelo == "Fotografia")
            {
                var frente = vis.GetComponentsInChildren<Renderer>().FirstOrDefault(r => r.name.StartsWith("Imagen"));
                if (frente && frente.bounds.center.z > vis.transform.position.z)
                    vis.transform.Rotate(0f, 180f, 0f);
            }
            Caja("Marcador de evidencia", vis ? vis.transform : go.transform, new Vector3(0f, 0.4f, 0f),
                new Vector3(0.18f, 0.18f, 0.18f), matOro, false);
            CrearLuzPuntual(go.transform, new Vector3(0f, 0.25f, -0.35f), new Color(1f, 0.80f, 0.16f), 4.2f, 2.0f);

            var ev = go.AddComponent<ColeccionableFinal>();
            ev.tipo = TipoColeccionable.Evidencia;
            ev.pruebaId = id;
            ev.colisionador = col;
            ev.visual = vis;
            return ev;
        }

        private static ColeccionableFinal CrearArchivoOperaciones(Transform padre, string id, Vector3 pos, Material matBase, Material matNucleo, Material matOro)
        {
            GameObject go = new GameObject(id + " Archivo Digital");
            go.transform.SetParent(padre, false);
            go.transform.position = pos;

            var col = go.AddComponent<BoxCollider>();
            col.isTrigger = true;
            col.size = new Vector3(1.2f, 1.3f, 1.2f);

            GameObject vis = new GameObject("Unidad digital");
            vis.transform.SetParent(go.transform, false);
            Caja("Cuerpo USB", vis.transform, Vector3.zero, new Vector3(0.46f, 0.62f, 0.24f), matBase, false);
            Caja("Núcleo datos", vis.transform, new Vector3(0f, 0.08f, -0.14f), new Vector3(0.28f, 0.34f, 0.08f), matNucleo, false);
            Caja("Conector dorado", vis.transform, new Vector3(0f, -0.40f, 0f), new Vector3(0.26f, 0.18f, 0.14f), matOro, false);
            CrearLuzPuntual(go.transform, new Vector3(0f, 0.2f, -0.4f), new Color(1f, 0.84f, 0.20f), 4.6f, 2.2f);

            var ev = go.AddComponent<ColeccionableFinal>();
            ev.tipo = TipoColeccionable.Evidencia;
            ev.pruebaId = id;
            ev.colisionador = col;
            ev.visual = vis;
            return ev;
        }

        private static ColeccionableFinal CrearExtraccion(Transform padre, Vector3 pos, Material matVerde)
        {
            GameObject go = new GameObject("Plataforma de extracción");
            go.transform.SetParent(padre, false);
            go.transform.position = pos;

            var col = go.AddComponent<BoxCollider>();
            col.isTrigger = true;
            col.center = new Vector3(0f, 1.0f, 0f);
            col.size = new Vector3(1.8f, 2.0f, 2.4f);

            InstanciarModelo("Extraccion", go.transform, Vector3.zero, Vector3.one);
            var baliza = Caja("Baliza extracción", go.transform, new Vector3(0f, 2.25f, 0.85f), new Vector3(0.55f, 0.25f, 0.25f), matVerde, false).GetComponent<Renderer>();
            var luz = CrearLuzPuntual(go.transform, new Vector3(0f, 2.1f, 0f), new Color(0.15f, 0.90f, 0.50f), 6.5f, 2.2f);

            var ext = go.AddComponent<ColeccionableFinal>();
            ext.tipo = TipoColeccionable.Extraccion;
            ext.colisionador = col;
            ext.indicadorRenderer = baliza;
            ext.luzIndicadora = luz;
            return ext;
        }

        private static void CrearBarril(Transform padre, Vector3 pos, Material matCuerpo, Material matBanda)
        {
            GameObject b = new GameObject("Bidón de residuos");
            b.transform.SetParent(padre, false);
            b.transform.position = pos;
            var cil = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            UnityEngine.Object.DestroyImmediate(cil.GetComponent<Collider>());
            cil.transform.SetParent(b.transform, false);
            cil.transform.localPosition = new Vector3(0f, 0.48f, 0f);
            cil.transform.localScale = new Vector3(0.58f, 0.48f, 0.58f);
            cil.GetComponent<Renderer>().sharedMaterial = matCuerpo;

            var banda = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            UnityEngine.Object.DestroyImmediate(banda.GetComponent<Collider>());
            banda.transform.SetParent(b.transform, false);
            banda.transform.localPosition = new Vector3(0f, 0.50f, 0f);
            banda.transform.localScale = new Vector3(0.60f, 0.10f, 0.60f);
            banda.GetComponent<Renderer>().sharedMaterial = matBanda;
        }

        private static void CrearPanorama(Transform padre, Camera camara, string nombreTex, float inicioX, float finX, float ampliacion, float altura)
        {
            var fondo = GameObject.CreatePrimitive(PrimitiveType.Quad);
            fondo.name = "Panorama " + nombreTex;
            UnityEngine.Object.DestroyImmediate(fondo.GetComponent<Collider>());
            fondo.transform.SetParent(padre, false);

            var tex = AssetDatabase.LoadAssetAtPath<Texture2D>(RutaPanoramas + nombreTex + ".jpg");
            string matPath = CarpetaMateriales + "/Panorama_" + nombreTex + ".mat";
            var mat = AssetDatabase.LoadAssetAtPath<Material>(matPath);
            if (!mat)
            {
                Shader plano = Shader.Find("Universal Render Pipeline/Unlit") ?? Shader.Find("Unlit/Texture");
                if (GraphicsSettings.currentRenderPipeline == null) plano = Shader.Find("Unlit/Texture");
                mat = new Material(plano);
                if (mat.HasProperty("_BaseMap")) mat.SetTexture("_BaseMap", tex);
                if (mat.HasProperty("_MainTex")) mat.SetTexture("_MainTex", tex);
                if (mat.HasProperty("_BaseColor")) mat.SetColor("_BaseColor", Color.white);
                AssetDatabase.CreateAsset(mat, matPath);
            }
            var r = fondo.GetComponent<MeshRenderer>();
            r.sharedMaterial = mat;
            r.shadowCastingMode = ShadowCastingMode.Off;
            r.receiveShadows = false;

            var p = fondo.AddComponent<PanoramaMisti>();
            p.camara = camara;
            p.inicioX = inicioX;
            p.finX = finX;
            p.ampliacion = ampliacion;
            p.altura = altura;
            p.Ajustar();
        }

        private static GameObject InstanciarModelo(string nombre, Transform padre, Vector3 pos, Vector3 escala)
        {
            var asset = AssetDatabase.LoadAssetAtPath<GameObject>(RutaModelos + nombre + ".fbx");
            if (!asset)
            {
                Debug.LogWarning("[GeneradorNivelesFinales] No se encontró modelo: " + nombre);
                return null;
            }
            var obj = (GameObject)PrefabUtility.InstantiatePrefab(asset, padre);
            obj.transform.localPosition = pos;
            obj.transform.localScale = escala;
            return obj;
        }

        private static GameObject CrearBarreraIndustrial(string nombre, Transform padre, Vector3 centro,
            Material acero, Material alerta)
        {
            var barrera = new GameObject(nombre);
            barrera.transform.SetParent(padre, false);
            barrera.transform.localPosition = centro;
            barrera.AddComponent<BoxCollider>().size = new Vector3(0.8f, 4.2f, 2.8f);
            foreach (float z in new[] { -1.2f, 1.2f })
                Tubo("Poste de cierre", barrera.transform, new Vector3(0f, -2.1f, z),
                    new Vector3(0f, 2.1f, z), 0.36f, acero);
            for (int i = 0; i < 6; i++)
            {
                float y = -1.8f + i * 0.72f;
                Tubo("Travesaño blindado", barrera.transform, new Vector3(0f, y, -1.2f),
                    new Vector3(0f, y, 1.2f), 0.38f, acero);
            }
            Tubo("Indicador de bloqueo", barrera.transform, new Vector3(0f, -1.9f, -1.39f),
                new Vector3(0f, 1.9f, -1.39f), 0.12f, alerta);
            return barrera;
        }

        private static void Tubo(string nombre, Transform padre, Vector3 desde, Vector3 hasta,
            float diametro, Material material)
        {
            var obj = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            obj.name = nombre;
            UnityEngine.Object.DestroyImmediate(obj.GetComponent<Collider>());
            obj.transform.SetParent(padre, false);
            obj.transform.localPosition = (desde + hasta) * 0.5f;
            obj.transform.localRotation = Quaternion.FromToRotation(Vector3.up, hasta - desde);
            obj.transform.localScale = new Vector3(diametro, Vector3.Distance(desde, hasta) * 0.5f, diametro);
            obj.GetComponent<Renderer>().sharedMaterial = material;
        }

        private static void CrearPlantaVolcanica(Transform fondo, Material terreno, Material acero,
            Material cobre, Material alerta)
        {
            var planta = new GameObject("Planta de extracción junto al Misti").transform;
            planta.SetParent(fondo, false);
            foreach (Vector2 sector in new[] { new Vector2(5f, 0f), new Vector2(17f, 2.4f),
                new Vector2(28f, 4f), new Vector2(45f, 8.2f), new Vector2(78f, 14.5f), new Vector2(87f, 14.5f) })
            {
                float x = sector.x;
                float y = sector.y;
                Caja("Cimiento de planta", planta, new Vector3(x, y - 1.8f, 5.2f),
                    new Vector3(8.5f, 3.4f, 6.0f), terreno, false);
                Tubo("Silo de mineral", planta, new Vector3(x, y, 5.1f), new Vector3(x, y + 4.4f, 5.1f), 2.4f, acero);
                Tubo("Collar de silo", planta, new Vector3(x, y + 3.72f, 5.1f),
                    new Vector3(x, y + 4.0f, 5.1f), 2.56f, cobre);
                Tubo("Chimenea", planta, new Vector3(x + 2.5f, y, 6.5f),
                    new Vector3(x + 2.5f, y + 6.3f, 6.5f), 0.72f, acero);
                Tubo("Remate de chimenea", planta, new Vector3(x + 2.5f, y + 5.9f, 6.5f),
                    new Vector3(x + 2.5f, y + 6.32f, 6.5f), 0.90f, cobre);
                Tubo("Tubería de cobre", planta, new Vector3(x - 3.5f, y + 2.25f, 3.5f),
                    new Vector3(x + 3.5f, y + 2.25f, 3.5f), 0.26f, cobre);
                foreach (float dx in new[] { -3.2f, 3.2f })
                    Tubo("Columna del tendido", planta, new Vector3(x + dx, y - 0.2f, 3.5f),
                        new Vector3(x + dx, y + 2.4f, 3.5f), 0.18f, acero);
                Tubo("Baliza industrial", planta, new Vector3(x + 2.95f, y + 2.2f, 3.4f),
                    new Vector3(x + 2.95f, y + 2.54f, 3.4f), 0.20f, alerta);
                InstanciarModelo("GaleriaTuberias", planta, new Vector3(x - 2.2f, y, 4.4f), Vector3.one * 0.9f);
            }

            var basalto = PrepararBasalto();
            Mesh malla = ObtenerRocaVolcanica();
            for (int i = 0; i < 12; i++)
            {
                float x = 1f + i * 7.7f;
                float y = Mathf.Lerp(-3.1f, 11f, i / 11f);
                CrearRoca("Ladera próxima del Misti", fondo, malla, basalto, new Vector3(x, y, 11f),
                    new Vector3(13f, 8f + i % 3 * 1.7f, 6.5f), i * 37f);
            }
        }

        private static Material PrepararBasalto() =>
            MaterialConGrano("BasaltoEstratificado", new Color(0.44f, 0.34f, 0.36f));

        private static Material MaterialConGrano(string nombre, Color color)
        {
            var material = Mat(nombre, color);
            var grano = AssetDatabase.LoadAssetAtPath<Texture2D>(CarpetaMateriales + "/GranoVolcanico.png");
            if (material.mainTexture != grano)
            {
                material.mainTexture = grano;
                EditorUtility.SetDirty(material);
            }
            return material;
        }

        private static readonly Vector2[] PerfilBiselado =
        {
            new Vector2(-0.5f, 0.25f), new Vector2(-0.40f, 0.5f), new Vector2(0.40f, 0.5f),
            new Vector2(0.5f, 0.25f), new Vector2(0.5f, -0.25f), new Vector2(0.39f, -0.5f),
            new Vector2(-0.39f, -0.5f), new Vector2(-0.5f, -0.25f)
        };

        private static readonly Vector2[] PerfilDerruido =
        {
            new Vector2(-0.5f, -0.5f), new Vector2(-0.47f, 0.31f), new Vector2(-0.30f, 0.5f),
            new Vector2(-0.14f, 0.34f), new Vector2(0.02f, 0.15f), new Vector2(0.20f, 0.30f),
            new Vector2(0.38f, 0.22f), new Vector2(0.5f, 0.06f), new Vector2(0.48f, -0.5f)
        };

        private static void PlataformaBiselada(string nombre, Transform padre, Vector3 centro, Vector3 tamano, Material material)
        {
            Caja(nombre + " (colisión)", padre, centro, tamano, material, true).GetComponent<Renderer>().enabled = false;
            DibujarPerfil(nombre, padre, PerfilBiselado, centro, tamano, material);
        }

        private static void DibujarPerfil(string nombre, Transform padre, Vector2[] perfil, Vector3 centro,
            Vector3 escala, Material material)
        {
            string nombreMalla = perfil == PerfilDerruido ? "MuroDerruido" : "PerfilBiselado";
            string ruta = CarpetaMateriales + "/" + nombreMalla + ".asset";
            Mesh malla = AssetDatabase.LoadAssetAtPath<Mesh>(ruta);
            if (!malla)
            {
                var vertices = new List<Vector3>();
                var uv = new List<Vector2>();
                void Cara(Vector3 a, Vector3 b, Vector3 c, bool canto)
                {
                    if (Vector3.Dot(Vector3.Cross(b - a, c - a), a + b + c) < 0f)
                        (b, c) = (c, b);
                    foreach (var v in new[] { a, b, c })
                    {
                        vertices.Add(v);
                        uv.Add((canto ? new Vector2(v.x + v.y, v.z) : new Vector2(v.x, v.y)) * 2.6f);
                    }
                }

                for (int i = 0; i < perfil.Length; i++)
                {
                    Vector2 a = perfil[i];
                    Vector2 b = perfil[(i + 1) % perfil.Length];
                    var frenteA = new Vector3(a.x, a.y, -0.5f);
                    var frenteB = new Vector3(b.x, b.y, -0.5f);
                    var fondoA = new Vector3(a.x, a.y, 0.5f);
                    var fondoB = new Vector3(b.x, b.y, 0.5f);
                    Cara(new Vector3(0f, 0f, -0.5f), frenteA, frenteB, false);
                    Cara(new Vector3(0f, 0f, 0.5f), fondoA, fondoB, false);
                    Cara(frenteA, frenteB, fondoA, true);
                    Cara(fondoA, frenteB, fondoB, true);
                }

                malla = new Mesh { name = nombreMalla };
                malla.SetVertices(vertices);
                malla.SetUVs(0, uv);
                malla.SetTriangles(Enumerable.Range(0, vertices.Count).ToArray(), 0);
                malla.RecalculateNormals();
                malla.RecalculateBounds();
                AssetDatabase.CreateAsset(malla, ruta);
            }
            CrearRoca(nombre, padre, malla, material, centro, escala, 0f);
        }

        private static void CrearCimientosOperaciones(Transform curso, Material acero, Material alerta)
        {
            Material hormigon = MaterialConGrano("HormigonCimientos", new Color(0.45f, 0.47f, 0.48f));
            var galeria = new GameObject("Subsuelo técnico de operaciones").transform;
            galeria.SetParent(curso, false);
            for (float x = -1f; x < 93f; x += 8f)
            {
                DibujarPerfil("Cajón de cimentación", galeria, PerfilBiselado, new Vector3(x, -3.8f, 0.4f),
                    new Vector3(8f, 3.7f, 3.5f), hormigon);
                DibujarPerfil("Nervio de hormigón", galeria, PerfilBiselado, new Vector3(x - 3.45f, -2.2f, -1.25f),
                    new Vector3(0.85f, 3.6f, 1.2f), hormigon);
                InstanciarModelo("GaleriaTuberias", galeria, new Vector3(x, -3.22f, -0.60f), new Vector3(1.65f, 0.75f, 0.68f));
                Tubo("Colector bajo el piso", galeria, new Vector3(x - 3.8f, -1.35f, -1.5f),
                    new Vector3(x + 3.8f, -1.35f, -1.5f), 0.30f, acero);
                Tubo("Luz de mantenimiento", galeria, new Vector3(x - 0.48f, -0.79f, -1.61f),
                    new Vector3(x + 0.48f, -0.79f, -1.61f), 0.10f, alerta);
            }
        }

        private static void CrearEstructuraViaducto(Transform curso, float inicio, float fin, float baseTablero, Material acero)
        {
            Material hormigon = MaterialConGrano("HormigonCimientos", new Color(0.45f, 0.47f, 0.48f));
            Material basalto = PrepararBasalto();
            Mesh roca = ObtenerRocaVolcanica();
            var estructura = new GameObject("Pilas y terreno bajo el viaducto").transform;
            estructura.SetParent(curso, false);
            int vanos = Mathf.Max(1, Mathf.CeilToInt((fin - inicio) / 7.2f));
            float paso = (fin - inicio) / vanos;
            for (int i = 0; i < vanos; i++)
            {
                float x = inicio + paso * (i + 0.5f);
                DibujarPerfil("Pila del viaducto", estructura, PerfilBiselado, new Vector3(x, baseTablero - 2.65f, 0.25f),
                    new Vector3(1.45f, 5.3f, 2.5f), hormigon);
                DibujarPerfil("Capitel de apoyo", estructura, PerfilBiselado, new Vector3(x, baseTablero - 0.50f, 0f),
                    new Vector3(3.25f, 1.0f, 3.4f), hormigon);
                Tubo("Diagonal de apoyo izquierda", estructura, new Vector3(x, baseTablero - 2.2f, -0.9f),
                    new Vector3(x - (paso * 0.5f - 0.25f), baseTablero - 0.22f, -1.42f), 0.19f, acero);
                Tubo("Diagonal de apoyo derecha", estructura, new Vector3(x, baseTablero - 2.2f, -0.9f),
                    new Vector3(x + (paso * 0.5f - 0.25f), baseTablero - 0.22f, -1.42f), 0.19f, acero);
                CrearRoca("Talud del viaducto", estructura, roca, basalto, new Vector3(x, -4.8f - i % 3 * 0.30f, 1.72f),
                    new Vector3(Mathf.Min(paso * 1.12f, 7.5f), 3.4f, 3.4f), i * 24f + inicio);
            }
        }

        private static void CrearRoca(string nombre, Transform padre, Mesh malla, Material material,
            Vector3 posicion, Vector3 escala, float giro)
        {
            var roca = new GameObject(nombre, typeof(MeshFilter), typeof(MeshRenderer));
            roca.transform.SetParent(padre, false);
            roca.transform.localPosition = posicion;
            roca.transform.localScale = escala;
            roca.transform.localRotation = Quaternion.Euler(0f, giro, 0f);
            roca.GetComponent<MeshFilter>().sharedMesh = malla;
            roca.GetComponent<MeshRenderer>().sharedMaterial = material;
        }

        private static Mesh ObtenerRocaVolcanica()
        {
            string ruta = CarpetaMateriales + "/RocaVolcanica.asset";
            var malla = AssetDatabase.LoadAssetAtPath<Mesh>(ruta);
            if (malla) return malla;

            const int lados = 7;
            var anillos = new Vector3[2, lados];
            var azar = new System.Random(2410);
            for (int fila = 0; fila < 2; fila++)
                for (int i = 0; i < lados; i++)
                {
                    float angulo = i * 2f * Mathf.PI / lados + fila * 0.3f;
                    float radio = 0.39f + (float)azar.NextDouble() * 0.13f;
                    float altura = (fila == 0 ? -0.32f : 0.27f) + (float)azar.NextDouble() * 0.15f;
                    anillos[fila, i] = new Vector3(Mathf.Cos(angulo) * radio, altura, Mathf.Sin(angulo) * radio);
                }

            var vertices = new List<Vector3>();
            var uv = new List<Vector2>();
            void Cara(Vector3 a, Vector3 b, Vector3 c)
            {
                Vector3 normal = Vector3.Cross(b - a, c - a);
                if (Vector3.Dot(normal, a + b + c) < 0f)
                {
                    (b, c) = (c, b);
                    normal = -normal;
                }
                foreach (var v in new[] { a, b, c })
                {
                    vertices.Add(v);
                    uv.Add(Mathf.Abs(normal.y) > Mathf.Abs(normal.z) && Mathf.Abs(normal.y) > Mathf.Abs(normal.x)
                        ? new Vector2(v.x, v.z) * 2f
                        : new Vector2(v.x + v.z, v.y) * 2f);
                }
            }

            for (int i = 0; i < lados; i++)
            {
                int n = (i + 1) % lados;
                Cara(anillos[0, i], anillos[0, n], anillos[1, i]);
                Cara(anillos[1, i], anillos[0, n], anillos[1, n]);
                Cara(anillos[1, i], anillos[1, n], new Vector3(0.10f, 0.52f, -0.08f));
                Cara(anillos[0, n], anillos[0, i], new Vector3(-0.06f, -0.48f, 0.10f));
            }

            malla = new Mesh { name = "Roca volcánica facetada" };
            malla.SetVertices(vertices);
            malla.SetUVs(0, uv);
            malla.SetTriangles(Enumerable.Range(0, vertices.Count).ToArray(), 0);
            malla.RecalculateNormals();
            malla.RecalculateBounds();
            AssetDatabase.CreateAsset(malla, ruta);
            return malla;
        }

        private static void CrearPiso(string nombre, Transform padre, float inicio, float fin, float profundidad,
            Material superficie, Material borde)
        {
            float centro = (inicio + fin) * 0.5f;
            float longitud = fin - inicio;
            Caja(nombre, padre, new Vector3(centro, -0.25f, 0f),
                new Vector3(longitud, 0.5f, profundidad), superficie, true);
            Caja(nombre + " · borde señalizado", padre, new Vector3(centro, -0.1f, -profundidad * 0.5f),
                new Vector3(longitud, 0.09f, 0.06f), borde, false);
        }

        private static GameObject Caja(string nombre, Transform padre, Vector3 posLocal, Vector3 tamano, Material mat, bool solida)
        {
            var obj = GameObject.CreatePrimitive(PrimitiveType.Cube);
            obj.name = nombre;
            obj.transform.SetParent(padre, false);
            obj.transform.localPosition = posLocal;
            obj.transform.localScale = tamano;
            if (mat) obj.GetComponent<Renderer>().sharedMaterial = mat;
            if (!solida) UnityEngine.Object.DestroyImmediate(obj.GetComponent<Collider>());
            return obj;
        }

        private static Light CrearLuzPuntual(Transform padre, Vector3 posLocal, Color color, float rango, float intensidad)
        {
            GameObject go = new GameObject("Luz puntual");
            go.transform.SetParent(padre, false);
            go.transform.localPosition = posLocal;
            var l = go.AddComponent<Light>();
            l.type = LightType.Point;
            l.color = color;
            l.range = rango;
            l.intensity = intensidad;
            l.shadows = LightShadows.None;
            return l;
        }

        private static Material Mat(string nombre, Color color, bool emisivo = false)
        {
            string ruta = CarpetaMateriales + "/" + nombre + ".mat";
            var mat = AssetDatabase.LoadAssetAtPath<Material>(ruta);
            if (mat) return mat;

            string shaderName = GraphicsSettings.currentRenderPipeline == null
                ? "Standard"
                : "Universal Render Pipeline/Lit";
            var shader = Shader.Find(shaderName) ?? Shader.Find("Standard");
            mat = new Material(shader);
            if (mat.HasProperty("_BaseColor")) mat.SetColor("_BaseColor", color);
            if (mat.HasProperty("_Color")) mat.SetColor("_Color", color);
            if (emisivo)
            {
                mat.EnableKeyword("_EMISSION");
                if (mat.HasProperty("_EmissionColor")) mat.SetColor("_EmissionColor", color * 0.75f);
            }
            AssetDatabase.CreateAsset(mat, ruta);
            return mat;
        }

        private static void AsegurarCarpeta(string p)
        {
            if (AssetDatabase.IsValidFolder(p)) return;
            string padre = p.Substring(0, p.LastIndexOf('/'));
            AsegurarCarpeta(padre);
            AssetDatabase.CreateFolder(padre, p.Substring(p.LastIndexOf('/') + 1));
        }
    }
}
