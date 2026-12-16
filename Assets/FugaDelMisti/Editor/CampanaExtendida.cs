using System;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;

namespace FugaDelMisti
{
    // Crea los niveles 4, 5 y 6 reutilizando los modelos, materiales y panoramas que ya existen.
    // Menú: Fuga del Misti > Campaña > Crear niveles 4 a 6 (más difíciles)
    public static class CampanaExtendida
    {
        const string Escenas = "Assets/FugaDelMisti/Scenes/Prototipos/";
        const string Base = Escenas + "AzoteasCentroI_Arte.unity";
        const string Arte = "Assets/FugaDelMisti/Arte/";
        const string Panoramas = "Assets/FugaDelMisti/DireccionArte/Panoramas/";
        const string Recursos = "Assets/FugaDelMisti/DireccionArte/Recursos/";

        static readonly string[] Nombres = { "AzoteasCentroIII", "TunelesAguaII", "FugaFinalChili" };

        [MenuItem("Fuga del Misti/Campaña/Crear niveles 4 a 6 (más difíciles)")]
        public static void Crear()
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode || !EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
            if (!AssetDatabase.LoadAssetAtPath<SceneAsset>(Base)) CampanaAzoteas.Preparar();
            if (!AssetDatabase.LoadAssetAtPath<SceneAsset>(Base))
            {
                Debug.LogWarning("Falta " + Base + ". Ejecuta primero Fuga del Misti > Campaña > Preparar tres niveles y abrir nivel 1.");
                return;
            }

            for (int i = 0; i < Nombres.Length; i++)
            {
                string destino = RutaCampana.CarpetaNiveles + "/" + Nombres[i] + ".unity";
                if (AssetDatabase.LoadAssetAtPath<SceneAsset>(destino)) continue;
                CrearNivel(destino, i + 4);
            }

            var lista = EditorBuildSettings.scenes.ToList();
            foreach (string nombre in Nombres)
            {
                string ruta = RutaCampana.CarpetaNiveles + "/" + nombre + ".unity";
                var item = lista.Find(e => e.path == ruta);
                if (item == null) lista.Add(new EditorBuildSettingsScene(ruta, true));
                else item.enabled = true;
            }
            EditorBuildSettings.scenes = lista.ToArray();
            AssetDatabase.SaveAssets();
            EditorSceneManager.OpenScene(RutaCampana.CarpetaNiveles + "/" + Nombres[0] + ".unity");
        }

        static void CrearNivel(string destino, int nivel)
        {
            var escena = EditorSceneManager.OpenScene(Base);
            var j = UnityEngine.Object.FindFirstObjectByType<AzoteasPrototype>();
            Transform p = new GameObject("Recorrido nivel " + nivel).transform;
            foreach (var col in new[] { j.guard, j.extraction, j.evidence, j.battery })
                col.transform.SetParent(p, true);
            UnityEngine.Object.DestroyImmediate(GameObject.Find("Recorrido"));
            var ciudad = GameObject.Find("Ciudad de fondo");
            if (ciudad) ciudad.SetActive(false);   // el fondo lo pone el panorama

            j.nivel = nivel;
            j.transform.position = new Vector3(0, .07f, 0);
            if (nivel == 4) Nivel4(j, p);
            else if (nivel == 5) Nivel5(j, p);
            else Nivel6(j, p);

            if (!EditorSceneManager.SaveScene(escena, destino)) throw new InvalidOperationException(destino);
        }

        // ---------------------------------------------------------------- NIVEL 4
        // Azoteas largas, 3 guardias, brechas de 4 a 4,5 unidades, 2 puntos de control.
        static void Nivel4(AzoteasPrototype j, Transform p)
        {
            float[] ini = { -3, 9, 19.5f, 31, 42.5f, 53, 65 };
            float[] fin = { 6, 15.5f, 27, 38, 49, 61, 78 };
            float[] alto = { 0, .5f, 1.1f, .6f, 1.3f, .7f, .2f };
            for (int i = 0; i < ini.Length; i++) Azotea(p, i + 1, ini[i], fin[i], alto[i], i);

            j.battery.transform.position = new Vector3(12.5f, alto[1] + .5f, 0);
            j.bateriasExtra = new[]
            {
                Clon(j.battery, p, "Batería 2", new Vector3(33f, alto[3] + .5f, 0)),
                Clon(j.battery, p, "Batería 3", new Vector3(54f, alto[5] + .5f, 0))
            };
            j.evidence.transform.position = new Vector3(36f, alto[3] + .54f, 0);
            Documento(j, p, new Vector3(60.3f, alto[5] + .6f, 0));

            j.guard.transform.position = new Vector3(23.25f, alto[2] + .76f, 0);
            j.guardiasExtra = new[]
            {
                Clon(j.guard, p, "Guardia 2", new Vector3(45.75f, alto[4] + .76f, 0)),
                Clon(j.guard, p, "Guardia 3", new Vector3(57f, alto[5] + .76f, 0))
            };
            j.extraction.transform.position = new Vector3(75f, alto[6] + .88f, 0);
            j.puntosControl = new[]
            {
                Punto(p, new Vector3(32f, alto[3] + .07f, 0)),
                Punto(p, new Vector3(53.6f, alto[5] + .07f, 0))
            };

            j.limiteCamara = 74f;
            j.velocidadGuardia = 2.0f; j.amplitudGuardia = 2.0f; j.consumoCombustible = 0.14f;
            Ambiente(j, new Color(.10f, .12f, .20f), new Color(.45f, .47f, .60f), new Color(.87f, .89f, 1f), .9f, 5.5f);
            Panorama(j, "Noche", 1.37f, -.16f);
        }

        // ---------------------------------------------------------------- NIVEL 5
        // Túnel con huecos en el piso (el último exige impulso), 2 compuertas, 2 purgas de vapor y un guardia, todo más rápido.
        static void Nivel5(AzoteasPrototype j, Transform p)
        {
            Fondo(p, 0, 76);
            Suelo(p, -1.5f, 13.5f);
            Suelo(p, 18f, 33f);
            Suelo(p, 37f, 52f);
            Suelo(p, 58f, 76f);
            Canal(p, -1.5f, 76f);

            j.battery.transform.position = new Vector3(5f, .6f, 0);
            j.bateriasExtra = new[]
            {
                Clon(j.battery, p, "Batería 2", new Vector3(31f, .6f, 0)),
                Clon(j.battery, p, "Batería 3", new Vector3(50.5f, .6f, 0))
            };

            j.hoja = Puerta(p, 9f);
            j.compuertasExtra = new[] { new AzoteasPrototype.Compuerta { hoja = Puerta(p, 21f), desfase = 2f } };
            var e1 = Estacion(p, 45f);
            j.vapor = e1.vapor; j.avisoVapor = e1.aviso; j.zonaVapor = e1.zona;
            var e2 = Estacion(p, 67f);
            e2.desfase = 1.5f;
            j.purgasExtra = new[] { e2 };

            j.guard.transform.position = new Vector3(25.5f, .76f, 0);
            j.evidence.transform.position = new Vector3(41f, .65f, 0);
            foreach (Transform hijo in j.evidence.transform) hijo.gameObject.SetActive(false);
            Modelo("MuestraAgua", j.evidence.transform, Vector3.down * .23f);
            j.extraction.transform.position = new Vector3(73.5f, .88f, 0);
            j.puntosControl = new[]
            {
                Punto(p, new Vector3(19f, .07f, 0)),
                Punto(p, new Vector3(38f, .07f, 0)),
                Punto(p, new Vector3(59f, .07f, 0))
            };

            j.limiteCamara = 72.5f;
            j.velocidadGuardia = 2.2f; j.amplitudGuardia = 1.6f;
            j.consumoCombustible = 0.15f; j.velocidadTunel = 1.25f;
            Ambiente(j, new Color(.09f, .17f, .20f), new Color(.51f, .63f, .66f), new Color(1f, .82f, .62f), .9f, 5.25f);
            Panorama(j, "Galeria", 1.12f, 0f);
        }

        // ---------------------------------------------------------------- NIVEL 6
        // 5 azoteas con 3 guardias y una brecha de 6 que exige impulso, luego una galería con compuertas, vapor y otra brecha de 6.
        static void Nivel6(AzoteasPrototype j, Transform p)
        {
            float[] ini = { -3, 9.5f, 23, 34, 45.5f };
            float[] fin = { 6, 17, 30, 41.5f, 54 };
            float[] alto = { 0, .5f, .9f, .6f, 0 };
            for (int i = 0; i < ini.Length; i++) Azotea(p, i + 1, ini[i], fin[i], alto[i], i);

            Fondo(p, 54, 102);
            Suelo(p, 54f, 75f);
            Suelo(p, 81f, 102f);
            Canal(p, 54f, 102f);

            j.battery.transform.position = new Vector3(3f, alto[0] + .5f, 0);
            j.bateriasExtra = new[]
            {
                Clon(j.battery, p, "Batería 2", new Vector3(11f, alto[1] + .5f, 0)),
                Clon(j.battery, p, "Batería 3", new Vector3(34.8f, alto[3] + .5f, 0)),
                Clon(j.battery, p, "Batería 4", new Vector3(72f, .5f, 0)),
                Clon(j.battery, p, "Batería 5", new Vector3(88.5f, .5f, 0))
            };
            j.evidence.transform.position = new Vector3(13.5f, alto[1] + .54f, 0);
            Documento(j, p, new Vector3(40.7f, alto[3] + .6f, 0));

            j.guard.transform.position = new Vector3(26.5f, alto[2] + .76f, 0);
            j.guardiasExtra = new[]
            {
                Clon(j.guard, p, "Guardia 2", new Vector3(37.75f, alto[3] + .76f, 0)),
                Clon(j.guard, p, "Guardia 3", new Vector3(49.5f, alto[4] + .76f, 0))
            };

            j.hoja = Puerta(p, 59f);
            j.compuertasExtra = new[] { new AzoteasPrototype.Compuerta { hoja = Puerta(p, 86f), desfase = 3f } };
            var e1 = Estacion(p, 66f);
            j.vapor = e1.vapor; j.avisoVapor = e1.aviso; j.zonaVapor = e1.zona;
            var e2 = Estacion(p, 93f);
            e2.desfase = 1.5f;
            j.purgasExtra = new[] { e2 };

            j.extraction.transform.position = new Vector3(99.5f, .88f, 0);
            j.puntosControl = new[]
            {
                Punto(p, new Vector3(23.5f, alto[2] + .07f, 0)),
                Punto(p, new Vector3(46f, alto[4] + .07f, 0)),
                Punto(p, new Vector3(82f, .07f, 0))
            };

            j.limiteCamara = 98.5f;
            j.velocidadGuardia = 2.4f; j.amplitudGuardia = 2.0f;
            j.consumoCombustible = 0.17f; j.velocidadTunel = 1.4f;
            Ambiente(j, new Color(.78f, .57f, .51f), new Color(.60f, .55f, .62f), new Color(1f, .84f, .66f), 1f, 5.5f);
            Panorama(j, "Atardecer", 1.37f, -.16f);
        }

        // ---------------------------------------------------------------- piezas reutilizables
        static void Azotea(Transform p, int n, float ini, float fin, float alto, int adorno)
        {
            float ancho = fin - ini, mitad = (fin + ini) / 2f;
            Caja("Azotea " + n, p, new Vector3(mitad, alto - 2.5f, 0), new Vector3(ancho, 5, 3.4f), "Sillar");
            int k = Mathf.CeilToInt(ancho / 2.6f);
            for (int a = 0; a < k; a++)
            {
                float x = ini + (a + .5f) * ancho / k;
                var arco = Modelo("Arcada", p, new Vector3(x, alto - 1.8f, -1.78f));
                arco.transform.localScale = new Vector3(ancho / k / 2.51f, 1, 1);
                Modelo("Pretil", p, new Vector3(x, alto, 1.48f)).transform.localScale = new Vector3(ancho / k / 2.5f, 1, 1);
            }
            if (adorno % 3 == 2) Modelo("Tanque", p, new Vector3(mitad + 1.4f, alto, 1.23f));
            else Modelo(adorno % 3 == 0 ? "TermaSolar" : "CasetaVentilacion", p, new Vector3(mitad, alto, 1.06f));
        }

        // Galería de tuberías de fondo, sin interrupciones (así los huecos del piso no dejan ver el vacío).
        static void Fondo(Transform p, float desde, float hasta)
        {
            for (float x = desde; x <= hasta; x += 3f)
                Modelo("GaleriaTuberias", p, new Vector3(x, 0, 2));
        }

        // Tramo de piso. La longitud debe ser múltiplo de 3 (cada pasarela mide 3).
        static void Suelo(Transform p, float ini, float fin)
        {
            int n = Mathf.RoundToInt((fin - ini) / 3f);
            for (int i = 0; i < n; i++)
                Modelo("Pasarela", p, new Vector3(ini + 1.5f + i * 3f, 0, 0));
            Caja("Suelo pasarela", p, new Vector3((ini + fin) / 2f, -.17f, 0), new Vector3(fin - ini, .34f, 2.75f), "Ventanas")
                .GetComponent<Renderer>().enabled = false;
        }

        static void Canal(Transform p, float ini, float fin)
        {
            Caja("Canal de agua", p, new Vector3((ini + fin) / 2f, -1.1f, -.6f), new Vector3(fin - ini, .2f, 5.9f), "Bateria", false);
        }

        static Transform Puerta(Transform p, float x)
        {
            var puerta = Grupo("Compuerta temporizada", p, new Vector3(x, 0, 0));
            Modelo("MarcoCompuerta", puerta, Vector3.zero);
            var hoja = Grupo("Hoja móvil", puerta, Vector3.zero);
            Modelo("HojaCompuerta", hoja, Vector3.zero);
            var col = hoja.gameObject.AddComponent<BoxCollider>();
            col.center = new Vector3(0, 1.4f, 0);
            col.size = new Vector3(.46f, 2.8f, 2.1f);
            return hoja;
        }

        static AzoteasPrototype.Purga Estacion(Transform p, float x)
        {
            var salida = Grupo("Estación de purga", p, new Vector3(x, 0, 0));
            Modelo("ValvulaVapor", salida, Vector3.zero);
            var aviso = Caja("Advertencia intermitente", salida, new Vector3(0, 2.3f, 1.6f), new Vector3(.55f, .55f, .12f), "Evidencia", false).GetComponent<Renderer>();
            var vapor = Grupo("Chorro de vapor", salida, Vector3.zero);
            for (int i = 0; i < 6; i++)
            {
                var nube = GameObject.CreatePrimitive(PrimitiveType.Sphere);
                nube.transform.SetParent(vapor, false);
                nube.transform.localPosition = new Vector3(Mathf.Sin(i) * .12f, .34f + i * .39f, 0);
                nube.transform.localScale = new Vector3(.33f + i * .12f, .68f, .45f + i * .07f);
                nube.GetComponent<Renderer>().sharedMaterial = AssetDatabase.LoadAssetAtPath<Material>("Assets/FugaDelMisti/Materials/Sillar.mat");
                UnityEngine.Object.DestroyImmediate(nube.GetComponent<Collider>());
            }
            var riesgo = salida.gameObject.AddComponent<BoxCollider>();
            riesgo.isTrigger = true;
            riesgo.center = new Vector3(0, 1.3f, 0);
            riesgo.size = new Vector3(.92f, 2.6f, 1.8f);
            return new AzoteasPrototype.Purga { vapor = vapor, aviso = aviso, zona = riesgo };
        }

        static void Documento(AzoteasPrototype j, Transform p, Vector3 pos)
        {
            string id = j.nivel == 4 ? "PR-011" : "PR-012";
            var doc = Grupo(id + " Guía de transporte", p, pos);
            var col = doc.gameObject.AddComponent<BoxCollider>();
            col.size = new Vector3(.86f, 1, .95f);
            col.isTrigger = true;
            j.documento = col;
            Modelo("GuiaTransporte", doc, Vector3.zero);
        }

        static Transform Punto(Transform p, Vector3 pos)
        {
            var punto = Grupo("Punto de control", p, pos);
            Caja("Mástil", punto, new Vector3(0, .9f, .9f), new Vector3(.12f, 1.8f, .12f), "Extraccion", false);
            Caja("Bandera", punto, new Vector3(.35f, 1.5f, .9f), new Vector3(.7f, .4f, .06f), "Extraccion", false);
            return punto;
        }

        // Copia un guardia o una batería (conserva el modelo y la animación).
        static Collider Clon(Collider origen, Transform p, string nombre, Vector3 pos)
        {
            var copia = UnityEngine.Object.Instantiate(origen.gameObject, p);
            copia.name = nombre;
            copia.transform.position = pos;
            return copia.GetComponent<Collider>();
        }

        static void Ambiente(AzoteasPrototype j, Color fondo, Color ambiente, Color sol, float intensidad, float tamano)
        {
            var cam = j.cameraRig.GetComponent<Camera>();
            cam.backgroundColor = fondo;
            cam.orthographicSize = tamano;
            RenderSettings.ambientMode = AmbientMode.Flat;
            RenderSettings.ambientLight = ambiente;
            var luz = UnityEngine.Object.FindObjectsByType<Light>(FindObjectsSortMode.None).FirstOrDefault(l => l.type == LightType.Directional);
            if (luz) { luz.color = sol; luz.intensity = intensidad; }
        }

        // Fondo pintado que ya usan los niveles ilustrados (Atardecer, Noche, Galeria).
        static void Panorama(AzoteasPrototype j, string tema, float ampliacion, float altura)
        {
            var cam = j.cameraRig.GetComponent<Camera>();
            var fondo = GameObject.CreatePrimitive(PrimitiveType.Quad);
            fondo.name = "Panorama en profundidad";
            UnityEngine.Object.DestroyImmediate(fondo.GetComponent<Collider>());
            var papel = AssetDatabase.LoadAssetAtPath<Material>(Recursos + tema + "/Panorama.mat");
            if (!papel)
            {
                var tex = AssetDatabase.LoadAssetAtPath<Texture2D>(Panoramas + tema + ".jpg");
                Shader plano = Shader.Find("Universal Render Pipeline/Unlit") ?? Shader.Find("Unlit/Texture");
                papel = new Material(plano);
                if (papel.HasProperty("_BaseMap")) papel.SetTexture("_BaseMap", tex);
                if (papel.HasProperty("_MainTex")) papel.SetTexture("_MainTex", tex);
            }
            var r = fondo.GetComponent<MeshRenderer>();
            r.sharedMaterial = papel;
            r.shadowCastingMode = ShadowCastingMode.Off;
            r.receiveShadows = false;
            var pan = fondo.AddComponent<PanoramaMisti>();
            pan.camara = cam;
            pan.finX = j.limiteCamara;
            pan.ampliacion = ampliacion;
            pan.altura = altura;
            pan.Ajustar();
        }

        static GameObject Modelo(string nombre, Transform parent, Vector3 local)
        {
            var asset = AssetDatabase.LoadAssetAtPath<GameObject>(Arte + "Modelos/" + nombre + ".fbx");
            var obj = (GameObject)PrefabUtility.InstantiatePrefab(asset, parent);
            obj.transform.localPosition = local;
            return obj;
        }

        static GameObject Caja(string nombre, Transform p, Vector3 pos, Vector3 size, string mat, bool solida = true)
        {
            var obj = GameObject.CreatePrimitive(PrimitiveType.Cube);
            obj.name = nombre;
            obj.transform.SetParent(p, false);
            obj.transform.localPosition = pos;
            obj.transform.localScale = size;
            obj.GetComponent<Renderer>().sharedMaterial = AssetDatabase.LoadAssetAtPath<Material>("Assets/FugaDelMisti/Materials/" + mat + ".mat");
            if (!solida) UnityEngine.Object.DestroyImmediate(obj.GetComponent<Collider>());
            return obj;
        }

        static Transform Grupo(string nombre, Transform p, Vector3 pos)
        {
            var t = new GameObject(nombre).transform;
            t.SetParent(p, false);
            t.localPosition = pos;
            return t;
        }
    }
}
