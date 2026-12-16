using System;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;

namespace FugaDelMisti
{
    /// <summary>
    /// Genera Assets/FugaDelMisti/Scenes/Campana/Nivel9.unity (Borde del Misti I)
    /// y la registra en EditorBuildSettings.
    /// </summary>
    public static class CreateNivel9Scene
    {
        private const string Escenas = "Assets/FugaDelMisti/Scenes/Prototipos/";
        private const string Arte = "Assets/FugaDelMisti/Arte/";
        private const string Materiales = "Assets/FugaDelMisti/Materials/";
        private const string Panoramas = "Assets/FugaDelMisti/DireccionArte/Panoramas/";
        private const string Recursos = "Assets/FugaDelMisti/DireccionArte/Recursos/";
        private const string BaseArte = Escenas + "AzoteasCentroI_Arte.unity";
        private const string Destino = RutaCampana.CarpetaNiveles + "/" + "Nivel9.unity";

        [MenuItem("Fuga del Misti/Campaña/Crear Nivel 9 (Borde del Misti I)")]
        public static void Crear()
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode ||
                !EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
                return;

            // 1) Escena base con el personaje real (Mensajero.fbx + MovimientoVisual)
            if (!AssetDatabase.LoadAssetAtPath<SceneAsset>(BaseArte))
                AzoteasArte.Abrir();

            var escena = EditorSceneManager.OpenScene(BaseArte);
            var j = UnityEngine.Object.FindFirstObjectByType<AzoteasPrototype>();
            if (j == null || j.guard == null || j.extraction == null || j.evidence == null || j.battery == null)
            {
                Debug.LogError("No se pudieron enlazar todas las referencias de AzoteasPrototype desde la escena base.");
                return;
            }

            // 2) Nuevo padre y reubicación conservando la posición mundial.
            //    Se hace ANTES de destruir "Recorrido", porque guard/extraction/evidence/battery
            //    pueden ser hijos suyos.
            Transform p = new GameObject("Recorrido nivel 9").transform;
            foreach (var col in new[] { j.guard, j.extraction, j.evidence, j.battery })
                col.transform.SetParent(p, true);

            GameObject recorridoViejo = GameObject.Find("Recorrido");
            if (recorridoViejo != null)
                UnityEngine.Object.DestroyImmediate(recorridoViejo);

            GameObject ciudad = GameObject.Find("Ciudad de fondo");
            if (ciudad != null)
                ciudad.SetActive(false);

            // 3) Parámetros generales
            j.nivel = 9;
            j.transform.position = new Vector3(0f, 0.07f, 0f);

            // Plataformas elevadas y escalonadas (X de -3 a 104, alturas de 0 a 3.1)
            //                 1      2     3     4     5     6     7     8     9
            float[] ini  = { -3f,   9f,  21f, 33.5f,  46f, 58.5f,  71f,  84f,  94f };
            float[] fin  = {  6f,  18f,  30f,  43f, 55.5f,  68f,  81f, 91.5f, 104f };
            float[] alto = {  0f, 0.9f, 1.9f, 1.0f, 2.3f, 1.5f, 2.7f, 1.9f, 3.1f };

            for (int i = 0; i < ini.Length; i++)
                Plataforma(p, i + 1, ini[i], fin[i], alto[i], i);

            // 4) Baterías para el propulsor, antes de cada subida marcada (1 base + 5 extra)
            j.battery.transform.position = new Vector3(12f, alto[1] + 0.55f, 0f);
            j.bateriasExtra = new[]
            {
                Clon(j.battery, p, "Batería 2", new Vector3(36f,   alto[3] + 0.55f, 0f)),
                Clon(j.battery, p, "Batería 3", new Vector3(48.4f, alto[4] + 0.55f, 0f)),
                Clon(j.battery, p, "Batería 4", new Vector3(61f,   alto[5] + 0.55f, 0f)),
                Clon(j.battery, p, "Batería 5", new Vector3(73f,   alto[6] + 0.55f, 0f)),
                Clon(j.battery, p, "Batería 6", new Vector3(86f,   alto[7] + 0.55f, 0f))
            };

            // 5) Prueba del Nivel 9: PR-010 · Fotografía de afectación arqueológica
            j.evidence.name = "PR-010 Afectación arqueológica";
            j.evidence.transform.position = new Vector3(79.5f, alto[6] + 0.55f, 0f);
            if (!SustituirSiExiste(j.evidence.transform, "FotografiaArqueologica", Vector3.zero))
                SustituirSiExiste(j.evidence.transform, "Fotografia", Vector3.zero);

            // 6) Vigilancia (1 base + 3 extra)
            j.guard.name = "Vigilante 1";
            j.guard.transform.position = new Vector3(27f, alto[2] + 0.76f, 0f);
            j.guardiasExtra = new[]
            {
                Clon(j.guard, p, "Vigilante 2", new Vector3(52f, alto[4] + 0.76f, 0f)),
                Clon(j.guard, p, "Vigilante 3", new Vector3(76f, alto[6] + 0.76f, 0f)),
                Clon(j.guard, p, "Vigilante 4", new Vector3(98f, alto[8] + 0.76f, 0f))
            };

            // 7) Compuertas con desfase
            j.hoja = Puerta(p, new Vector3(16.2f, alto[1], 0f));
            j.compuertasExtra = new[]
            {
                new AzoteasPrototype.Compuerta { hoja = Puerta(p, new Vector3(65.5f, alto[5], 0f)), desfase = 1.8f }
            };

            // 8) Purgas temporizadas
            var e1 = Estacion(p, new Vector3(40f, alto[3], 0f));
            j.vapor = e1.vapor;
            j.avisoVapor = e1.aviso;
            j.zonaVapor = e1.zona;

            var e2 = Estacion(p, new Vector3(89.5f, alto[7], 0f));
            e2.desfase = 1.4f;
            j.purgasExtra = new[] { e2 };

            // 9) Puntos de control y extracción
            j.puntosControl = new[]
            {
                Punto(p, new Vector3(22f,   alto[2] + 0.07f, 0f)),
                Punto(p, new Vector3(46.8f, alto[4] + 0.07f, 0f)),
                Punto(p, new Vector3(72f,   alto[6] + 0.07f, 0f)),
                Punto(p, new Vector3(94.8f, alto[8] + 0.07f, 0f))
            };
            j.extraction.transform.position = new Vector3(101.5f, alto[8] + 0.88f, 0f);

            // 10) Dificultad y ambiente de atardecer en altura
            j.limiteCamara = 102f;
            j.velocidadGuardia = 2.5f;
            j.amplitudGuardia = 2.2f;
            j.consumoCombustible = 0.15f;   // equilibrado para usar el propulsor en las subidas
            j.velocidadTunel = 1.5f;

            Ambiente(j,
                fondo: new Color(0.34f, 0.21f, 0.24f),
                ambiente: new Color(0.58f, 0.47f, 0.47f),
                sol: new Color(1.0f, 0.62f, 0.36f),
                intensidad: 1.1f,
                tamano: 5.8f);

            string tema = ElegirTema("Misti", "Borde", "Galeria");
            bool conPanorama = Panorama(j, tema, 1.25f, 0.8f);
            if (!conPanorama)
                ModeloSiExiste("Misti", p, new Vector3(52f, 1f, 32f));

            // 11) Guardar y registrar
            if (!EditorSceneManager.SaveScene(escena, Destino))
                throw new InvalidOperationException("No se pudo guardar " + Destino);

            RegistrarBuildSettings(Destino);
            AssetDatabase.SaveAssets();
            Selection.activeGameObject = j.gameObject;
            Debug.Log("Nivel 9 creado en " + Destino + " (panorama: " + (conPanorama ? tema : "no disponible") + ")");
        }

        // ------------------------------------------------------------------
        // Construcción del recorrido
        // ------------------------------------------------------------------

        private static void Plataforma(Transform p, int n, float ini, float fin, float alto, int adorno)
        {
            float ancho = fin - ini;
            float mitad = (ini + fin) * 0.5f;

            // Bloque que llega hasta y = -6 para que las plataformas altas no floten.
            float profundo = alto + 6f;
            Caja("Plataforma " + n, p, new Vector3(mitad, alto - profundo * 0.5f, 0f),
                new Vector3(ancho, profundo, 3.4f), "Sillar", true);

            int k = Mathf.Max(1, Mathf.CeilToInt(ancho / 2.6f));
            for (int a = 0; a < k; a++)
            {
                float x = ini + (a + 0.5f) * ancho / k;
                GameObject arco = ModeloSiExiste("Arcada", p, new Vector3(x, alto - 1.8f, -1.78f));
                if (arco != null)
                    arco.transform.localScale = new Vector3(ancho / k / 2.51f, 1f, 1f);

                GameObject pretil = ModeloSiExiste("Pretil", p, new Vector3(x, alto, 1.48f));
                if (pretil != null)
                    pretil.transform.localScale = new Vector3(ancho / k / 2.5f, 1f, 1f);
            }

            if (adorno % 3 == 2)
                ModeloSiExiste("Tanque", p, new Vector3(mitad + 1.4f, alto, 1.23f));
            else
                ModeloSiExiste(adorno % 3 == 0 ? "CasetaVentilacion" : "TermaSolar", p, new Vector3(mitad, alto, 1.06f));
        }

        private static Transform Puerta(Transform p, Vector3 pos)
        {
            Transform puerta = Grupo("Compuerta", p, pos);
            ModeloSiExiste("MarcoCompuerta", puerta, Vector3.zero);
            Transform hoja = Grupo("Hoja móvil", puerta, Vector3.zero);
            ModeloSiExiste("HojaCompuerta", hoja, Vector3.zero);
            BoxCollider col = hoja.gameObject.AddComponent<BoxCollider>();
            col.center = new Vector3(0f, 1.4f, 0f);
            col.size = new Vector3(0.46f, 2.8f, 2.1f);
            return hoja;
        }

        private static AzoteasPrototype.Purga Estacion(Transform p, Vector3 pos)
        {
            Transform salida = Grupo("Estación de purga", p, pos);
            ModeloSiExiste("ValvulaVapor", salida, Vector3.zero);

            // Aviso: padre vacío + hijo primitivo "Malla"; el Renderer se obtiene del hijo.
            GameObject avisoObj = Caja("Advertencia intermitente", salida, new Vector3(0f, 2.3f, 1.6f),
                new Vector3(0.55f, 0.55f, 0.12f), "Evidencia", false);
            Renderer aviso = avisoObj.GetComponentInChildren<Renderer>();

            Transform vapor = Grupo("Chorro de vapor", salida, Vector3.zero);
            Material matSillar = AssetDatabase.LoadAssetAtPath<Material>(Materiales + "Sillar.mat");

            for (int i = 0; i < 6; i++)
            {
                GameObject nube = GameObject.CreatePrimitive(PrimitiveType.Sphere);
                nube.transform.SetParent(vapor, false);
                nube.transform.localPosition = new Vector3(Mathf.Sin(i) * 0.12f, 0.34f + i * 0.39f, 0f);
                nube.transform.localScale = new Vector3(0.33f + i * 0.12f, 0.68f, 0.45f + i * 0.07f);
                Renderer r = nube.GetComponent<Renderer>();
                if (matSillar != null && r != null) r.sharedMaterial = matSillar;
                Collider c = nube.GetComponent<Collider>();
                if (c != null) UnityEngine.Object.DestroyImmediate(c);
            }

            BoxCollider riesgo = salida.gameObject.AddComponent<BoxCollider>();
            riesgo.isTrigger = true;
            riesgo.center = new Vector3(0f, 1.3f, 0f);
            riesgo.size = new Vector3(0.92f, 2.6f, 1.8f);
            return new AzoteasPrototype.Purga { vapor = vapor, aviso = aviso, zona = riesgo };
        }

        private static Transform Punto(Transform p, Vector3 pos)
        {
            Transform punto = Grupo("Punto de control", p, pos);
            Caja("Mástil", punto, new Vector3(0f, 0.9f, 0.9f), new Vector3(0.12f, 1.8f, 0.12f), "Extraccion", false);
            Caja("Bandera", punto, new Vector3(0.35f, 1.5f, 0.9f), new Vector3(0.7f, 0.4f, 0.06f), "Extraccion", false);
            return punto;
        }

        private static Collider Clon(Collider origen, Transform p, string nombre, Vector3 pos)
        {
            GameObject copia = UnityEngine.Object.Instantiate(origen.gameObject, p);
            copia.name = nombre;
            copia.transform.position = pos;
            return copia.GetComponent<Collider>();
        }

        // ------------------------------------------------------------------
        // Ambiente y panorama
        // ------------------------------------------------------------------

        private static void Ambiente(AzoteasPrototype j, Color fondo, Color ambiente, Color sol,
            float intensidad, float tamano)
        {
            Camera cam = ObtenerCamara(j);
            if (cam != null)
            {
                cam.backgroundColor = fondo;
                cam.orthographicSize = tamano;
            }
            RenderSettings.ambientMode = AmbientMode.Flat;
            RenderSettings.ambientLight = ambiente;
            Light luz = UnityEngine.Object.FindObjectsByType<Light>(FindObjectsSortMode.None)
                .FirstOrDefault(l => l.type == LightType.Directional);
            if (luz != null)
            {
                luz.color = sol;
                luz.intensity = intensidad;
            }
        }

        private static Camera ObtenerCamara(AzoteasPrototype j)
        {
            if (j.cameraRig != null)
            {
                Camera c = j.cameraRig.GetComponentInChildren<Camera>();
                if (c != null) return c;
            }
            GameObject lateral = GameObject.Find("Cámara lateral");
            if (lateral != null)
            {
                Camera c = lateral.GetComponent<Camera>();
                if (c != null) return c;
            }
            return Camera.main;
        }

        /// <summary>Devuelve el primer tema que tenga material o textura; si ninguno, el último.</summary>
        private static string ElegirTema(params string[] candidatos)
        {
            foreach (string t in candidatos)
            {
                if (AssetDatabase.LoadAssetAtPath<Material>(Recursos + t + "/Panorama.mat") != null ||
                    AssetDatabase.LoadAssetAtPath<Texture2D>(Panoramas + t + ".jpg") != null)
                    return t;
            }
            return candidatos[candidatos.Length - 1];
        }

        private static bool Panorama(AzoteasPrototype j, string tema, float ampliacion, float altura)
        {
            Camera cam = ObtenerCamara(j);
            Type panTipo = Type.GetType("FugaDelMisti.PanoramaMisti, Assembly-CSharp");
            if (cam == null || panTipo == null) return false;

            GameObject fondo = GameObject.CreatePrimitive(PrimitiveType.Quad);
            fondo.name = "Panorama en profundidad";
            Collider colFondo = fondo.GetComponent<Collider>();
            if (colFondo != null) UnityEngine.Object.DestroyImmediate(colFondo);

            Material papel = AssetDatabase.LoadAssetAtPath<Material>(Recursos + tema + "/Panorama.mat");
            if (papel == null)
            {
                Texture2D tex = AssetDatabase.LoadAssetAtPath<Texture2D>(Panoramas + tema + ".jpg");
                Shader plano = Shader.Find("Universal Render Pipeline/Unlit") ?? Shader.Find("Unlit/Texture");
                papel = new Material(plano);
                if (tex != null)
                {
                    if (papel.HasProperty("_BaseMap")) papel.SetTexture("_BaseMap", tex);
                    if (papel.HasProperty("_MainTex")) papel.SetTexture("_MainTex", tex);
                }
            }

            MeshRenderer r = fondo.GetComponent<MeshRenderer>();
            r.sharedMaterial = papel;
            r.shadowCastingMode = ShadowCastingMode.Off;
            r.receiveShadows = false;

            Component pan = fondo.AddComponent(panTipo);
            pan.GetType().GetField("camara")?.SetValue(pan, cam);
            pan.GetType().GetField("finX")?.SetValue(pan, j.limiteCamara);
            pan.GetType().GetField("ampliacion")?.SetValue(pan, ampliacion);
            pan.GetType().GetField("altura")?.SetValue(pan, altura);
            pan.GetType().GetMethod("Ajustar")?.Invoke(pan, null);
            return true;
        }

        // ------------------------------------------------------------------
        // Utilidades
        // ------------------------------------------------------------------

        private static GameObject ModeloSiExiste(string nombre, Transform padre, Vector3 posicion)
        {
            GameObject asset = AssetDatabase.LoadAssetAtPath<GameObject>(Arte + "Modelos/" + nombre + ".fbx");
            if (asset == null) return null;
            GameObject visual = (GameObject)PrefabUtility.InstantiatePrefab(asset, padre);
            if (visual == null) return null;
            visual.transform.localPosition = posicion;
            return visual;
        }

        private static bool SustituirSiExiste(Transform padre, string nombreModelo, Vector3 pos)
        {
            GameObject asset = AssetDatabase.LoadAssetAtPath<GameObject>(Arte + "Modelos/" + nombreModelo + ".fbx");
            if (asset == null) return false;
            foreach (Transform hijo in padre)
                hijo.gameObject.SetActive(false);
            GameObject visual = (GameObject)PrefabUtility.InstantiatePrefab(asset, padre);
            if (visual == null) return false;
            visual.transform.localPosition = pos;
            return true;
        }

        /// <summary>
        /// Padre vacío con (opcionalmente) BoxCollider e hijo primitivo Cube "Malla"
        /// que lleva el Renderer. Nunca se llama a GetComponent&lt;Renderer&gt;() sobre el padre vacío.
        /// </summary>
        private static GameObject Caja(string nombre, Transform p, Vector3 pos, Vector3 size, string mat, bool solida = true)
        {
            GameObject obj = new GameObject(nombre);
            obj.transform.SetParent(p, false);
            obj.transform.localPosition = pos;

            if (solida)
            {
                BoxCollider col = obj.AddComponent<BoxCollider>();
                col.size = size;
            }

            GameObject malla = GameObject.CreatePrimitive(PrimitiveType.Cube);
            malla.name = "Malla";
            malla.transform.SetParent(obj.transform, false);
            malla.transform.localScale = size;

            Material material = AssetDatabase.LoadAssetAtPath<Material>(Materiales + mat + ".mat");
            Renderer render = malla.GetComponentInChildren<Renderer>();
            if (material != null && render != null)
                render.sharedMaterial = material;

            Collider colMalla = malla.GetComponent<Collider>();
            if (colMalla != null) UnityEngine.Object.DestroyImmediate(colMalla);
            return obj;
        }

        private static Transform Grupo(string nombre, Transform p, Vector3 pos)
        {
            Transform t = new GameObject(nombre).transform;
            t.SetParent(p, false);
            t.localPosition = pos;
            return t;
        }

        private static void RegistrarBuildSettings(string rutaEscena)
        {
            var lista = EditorBuildSettings.scenes.ToList();
            var item = lista.Find(e => e.path == rutaEscena);
            if (item == null)
                lista.Add(new EditorBuildSettingsScene(rutaEscena, true));
            else
                item.enabled = true;
            EditorBuildSettings.scenes = lista.ToArray();
        }
    }
}
