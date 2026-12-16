using System;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;

namespace FugaDelMisti
{
    public static class CreateNivel7Scene
    {
        private const string Escenas = "Assets/FugaDelMisti/Scenes/Prototipos/";
        private const string Arte = "Assets/FugaDelMisti/Arte/";
        private const string Panoramas = "Assets/FugaDelMisti/DireccionArte/Panoramas/";
        private const string Recursos = "Assets/FugaDelMisti/DireccionArte/Recursos/";
        private const string BaseArte = Escenas + "AzoteasCentroI_Arte.unity";
        private const string Destino = RutaCampana.CarpetaNiveles + "/" + "Nivel7.unity";

        [MenuItem("Fuga del Misti/Campaña/Crear Nivel 7 (Zona Industrial I)")]
        public static void Crear()
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode ||
                !EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
                return;

            if (!AssetDatabase.LoadAssetAtPath<SceneAsset>(BaseArte))
                AzoteasArte.Abrir();

            var escena = EditorSceneManager.OpenScene(BaseArte);
            var j = UnityEngine.Object.FindFirstObjectByType<AzoteasPrototype>();
            if (j == null || j.guard == null || j.extraction == null || j.evidence == null || j.battery == null)
            {
                Debug.LogError("No se pudieron enlazar todas las referencias de AzoteasPrototype desde la escena base.");
                return;
            }

            Transform p = new GameObject("Recorrido nivel 7").transform;
            foreach (var col in new[] { j.guard, j.extraction, j.evidence, j.battery })
                col.transform.SetParent(p, true);

            GameObject recorridoViejo = GameObject.Find("Recorrido");
            if (recorridoViejo != null)
                UnityEngine.Object.DestroyImmediate(recorridoViejo);

            GameObject ciudad = GameObject.Find("Ciudad de fondo");
            if (ciudad != null)
                ciudad.SetActive(false);

            j.nivel = 7;
            j.transform.position = new Vector3(0f, 0.07f, 0f);

            // Plataformas industriales escalonadas (longitud total ~88 unidades)
            float[] ini = { -3f, 8.5f, 20.5f, 33f, 45.5f, 58.5f, 72f };
            float[] fin = { 5.5f, 17f, 29.5f, 41.5f, 54.5f, 68f, 88f };
            float[] alto = { 0f, 0.5f, 1.0f, 0.4f, 1.1f, 0.6f, 0.2f };

            for (int i = 0; i < ini.Length; i++)
                Plataforma(p, i + 1, ini[i], fin[i], alto[i], i);

            FondoTuberias(p, -3f, 88f);
            Canal(p, -3f, 88f);

            // Baterías
            j.battery.transform.position = new Vector3(13f, alto[1] + 0.55f, 0f);
            j.bateriasExtra = new[]
            {
                Clon(j.battery, p, "Batería 2", new Vector3(47.5f, alto[4] + 0.55f, 0f)),
                Clon(j.battery, p, "Batería 3", new Vector3(64f, alto[5] + 0.55f, 0f))
            };

            // Prueba del Nivel 7: PR-008 · Registro industrial
            j.evidence.name = "PR-008 Registro industrial";
            j.evidence.transform.position = new Vector3(37.5f, alto[3] + 0.55f, 0f);
            SustituirSiExiste(j.evidence.transform, "GuiaTransporte", Vector3.zero);

            // Drones / patrullas
            j.guard.name = "Dron patrullero 1";
            j.guard.transform.position = new Vector3(25f, alto[2] + 0.76f, 0f);
            j.guardiasExtra = new[]
            {
                Clon(j.guard, p, "Dron patrullero 2", new Vector3(51f, alto[4] + 0.76f, 0f)),
                Clon(j.guard, p, "Dron patrullero 3", new Vector3(76.5f, alto[6] + 0.76f, 0f))
            };

            // Maquinaria pesada: compuertas y purgas temporizadas
            j.hoja = Puerta(p, new Vector3(15.2f, alto[1], 0f));
            j.compuertasExtra = new[]
            {
                new AzoteasPrototype.Compuerta { hoja = Puerta(p, new Vector3(61.5f, alto[5], 0f)), desfase = 2.2f }
            };

            var e1 = Estacion(p, new Vector3(35.2f, alto[3], 0f));
            j.vapor = e1.vapor;
            j.avisoVapor = e1.aviso;
            j.zonaVapor = e1.zona;

            var e2 = Estacion(p, new Vector3(74.2f, alto[6], 0f));
            e2.desfase = 1.6f;
            j.purgasExtra = new[] { e2 };

            // Puntos de control y extracción
            j.puntosControl = new[]
            {
                Punto(p, new Vector3(21.2f, alto[2] + 0.07f, 0f)),
                Punto(p, new Vector3(46.2f, alto[4] + 0.07f, 0f)),
                Punto(p, new Vector3(72.6f, alto[6] + 0.07f, 0f))
            };
            j.extraction.transform.position = new Vector3(84.5f, alto[6] + 0.88f, 0f);

            // Dificultad y ambiente industrial
            j.limiteCamara = 86f;
            j.velocidadGuardia = 2.15f;
            j.amplitudGuardia = 2.0f;
            j.consumoCombustible = 0.16f;
            j.velocidadTunel = 1.25f;

            Ambiente(j,
                fondo: new Color(0.10f, 0.14f, 0.18f),
                ambiente: new Color(0.46f, 0.51f, 0.57f),
                sol: new Color(1.0f, 0.85f, 0.65f),
                intensidad: 1.0f,
                tamano: 5.35f);

            Panorama(j, "Galeria", 1.15f, 0f);

            if (!EditorSceneManager.SaveScene(escena, Destino))
                throw new InvalidOperationException("No se pudo guardar " + Destino);

            RegistrarBuildSettings(Destino);
            AssetDatabase.SaveAssets();
            Selection.activeGameObject = j.gameObject;
        }

        private static void Plataforma(Transform p, int n, float ini, float fin, float alto, int adorno)
        {
            float ancho = fin - ini;
            float mitad = (ini + fin) * 0.5f;

            Caja("Plataforma " + n, p, new Vector3(mitad, alto - 2.5f, 0f), new Vector3(ancho, 5f, 3.4f), "Sillar", true);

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

        private static void FondoTuberias(Transform p, float desde, float hasta)
        {
            for (float x = desde; x <= hasta; x += 3f)
                ModeloSiExiste("GaleriaTuberias", p, new Vector3(x, 0f, 2f));
        }

        private static void Canal(Transform p, float ini, float fin)
        {
            Caja("Canal de agua", p, new Vector3((ini + fin) * 0.5f, -1.1f, -0.6f),
                new Vector3(fin - ini, 0.2f, 5.9f), "Bateria", false);
        }

        private static Transform Puerta(Transform p, Vector3 pos)
        {
            Transform puerta = Grupo("Compuerta industrial", p, pos);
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
            var avisoObj = Caja("Advertencia intermitente", salida, new Vector3(0f, 2.3f, 1.6f),
                new Vector3(0.55f, 0.55f, 0.12f), "Evidencia", false);
            Renderer aviso = avisoObj.GetComponentInChildren<Renderer>();

            Transform vapor = Grupo("Chorro de vapor", salida, Vector3.zero);
            Material matSillar = AssetDatabase.LoadAssetAtPath<Material>("Assets/FugaDelMisti/Materials/Sillar.mat");

            for (int i = 0; i < 6; i++)
            {
                GameObject nube = GameObject.CreatePrimitive(PrimitiveType.Sphere);
                nube.transform.SetParent(vapor, false);
                nube.transform.localPosition = new Vector3(Mathf.Sin(i) * 0.12f, 0.34f + i * 0.39f, 0f);
                nube.transform.localScale = new Vector3(0.33f + i * 0.12f, 0.68f, 0.45f + i * 0.07f);
                if (matSillar != null) nube.GetComponent<Renderer>().sharedMaterial = matSillar;
                UnityEngine.Object.DestroyImmediate(nube.GetComponent<Collider>());
            }

            BoxCollider riesgo = salida.gameObject.AddComponent<BoxCollider>();
            riesgo.isTrigger = true;
            riesgo.center = new Vector3(0f, 1.3f, 0f);
            riesgo.size = new Vector3(0.92f, 2.6f, 1.8f);
            return new AzoteasPrototype.Purga { vapor = vapor, aviso = aviso, zona = riesgo };
        }

        private static void SustituirSiExiste(Transform padre, string nombreModelo, Vector3 pos)
        {
            GameObject asset = AssetDatabase.LoadAssetAtPath<GameObject>(Arte + "Modelos/" + nombreModelo + ".fbx");
            if (asset == null) return;
            foreach (Transform hijo in padre)
                hijo.gameObject.SetActive(false);
            GameObject visual = (GameObject)PrefabUtility.InstantiatePrefab(asset, padre);
            visual.transform.localPosition = pos;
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

        private static void Ambiente(AzoteasPrototype j, Color fondo, Color ambiente, Color sol,
            float intensidad, float tamano)
        {
            Camera cam = j.cameraRig != null ? j.cameraRig.GetComponent<Camera>() : Camera.main;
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

        private static void Panorama(AzoteasPrototype j, string tema, float ampliacion, float altura)
        {
            Camera cam = j.cameraRig != null ? j.cameraRig.GetComponent<Camera>() : Camera.main;
            Type panTipo = Type.GetType("FugaDelMisti.PanoramaMisti, Assembly-CSharp");
            if (cam == null || panTipo == null) return;

            GameObject fondo = GameObject.CreatePrimitive(PrimitiveType.Quad);
            fondo.name = "Panorama en profundidad";
            UnityEngine.Object.DestroyImmediate(fondo.GetComponent<Collider>());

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
        }

        private static GameObject ModeloSiExiste(string nombre, Transform padre, Vector3 posicion)
        {
            GameObject asset = AssetDatabase.LoadAssetAtPath<GameObject>(Arte + "Modelos/" + nombre + ".fbx");
            if (asset == null) return null;
            GameObject visual = (GameObject)PrefabUtility.InstantiatePrefab(asset, padre);
            visual.transform.localPosition = posicion;
            return visual;
        }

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

            Material material = AssetDatabase.LoadAssetAtPath<Material>("Assets/FugaDelMisti/Materials/" + mat + ".mat");
            if (material != null)
                malla.GetComponent<Renderer>().sharedMaterial = material;

            UnityEngine.Object.DestroyImmediate(malla.GetComponent<Collider>());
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