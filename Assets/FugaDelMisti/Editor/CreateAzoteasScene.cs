using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;

namespace FugaDelMisti
{
    public static class CreateAzoteasScene
    {
        private const string Root = "Assets/FugaDelMisti";
        private const string ScenePath = Root + "/Scenes/Prototipos/AzoteasCentroI.unity";

        [MenuItem("Fuga del Misti/Crear o abrir Azoteas del Centro I")]
        public static void CreateOrOpen()
        {
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
                return;

            if (AssetDatabase.LoadAssetAtPath<SceneAsset>(ScenePath) != null)
            {
                EditorSceneManager.OpenScene(ScenePath);
                return;
            }

            Directory.CreateDirectory(Root + "/Scenes/Prototipos");
            Directory.CreateDirectory(Root + "/Materials");
            AssetDatabase.Refresh();

            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene);
            RenderSettings.ambientMode = AmbientMode.Flat;
            RenderSettings.ambientLight = new Color(0.55f, 0.49f, 0.45f);
            RenderSettings.skybox = null;

            Material stone = MakeMaterial("Sillar", new Color(0.86f, 0.73f, 0.57f));
            Material trim = MakeMaterial("Terracota", new Color(0.60f, 0.26f, 0.19f));
            Material building = MakeMaterial("Ciudad", new Color(0.57f, 0.46f, 0.43f));
            Material shadow = MakeMaterial("Ventanas", new Color(0.19f, 0.16f, 0.22f));
            Material gold = MakeMaterial("Evidencia", new Color(1.0f, 0.70f, 0.07f));
            Material green = MakeMaterial("Extraccion", new Color(0.12f, 0.72f, 0.44f));
            Material blue = MakeMaterial("Bateria", new Color(0.14f, 0.67f, 0.94f));
            Material navy = MakeMaterial("Mensajero", new Color(0.08f, 0.27f, 0.39f));

            Transform city = new GameObject("Ciudad de fondo").transform;
            for (int i = 0; i < 12; i++)
            {
                float height = 2.8f + (i * 7 % 5) * 0.65f;
                float x = -13f + i * 5.5f;
                Decoration("Edificio", new Vector3(x, height / 2f - 1.8f, 10f),
                    new Vector3(4.9f, height, 4f), building, city);
                for (int window = -1; window <= 1; window++)
                {
                    Decoration("Ventana", new Vector3(x + window * 1.35f, height - 3.0f, 7.95f),
                        new Vector3(0.55f, 0.95f, 0.1f), shadow, city);
                }
            }

            GameObject volcano = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            volcano.name = "Silueta del Misti";
            volcano.transform.SetParent(city);
            volcano.transform.position = new Vector3(22f, 1.8f, 32f);
            volcano.transform.localScale = new Vector3(30f, 13f, 6f);
            volcano.GetComponent<Renderer>().sharedMaterial = building;
            Object.DestroyImmediate(volcano.GetComponent<Collider>());

            Transform course = new GameObject("Recorrido").transform;
            Roof("Inicio", 3f, 9f, 0f, stone, trim, course);
            Roof("Azotea de la evidencia", 14f, 9f, 0.55f, stone, trim, course);
            Roof("Azotea de extracción", 26.4f, 11.4f, 0.15f, stone, trim, course);
            for (int i = 0; i < 3; i++)
            {
                Decoration("Caja de servicio", new Vector3(11.5f + i * 0.85f, 0.96f, 1.35f),
                    new Vector3(0.65f, 0.82f, 0.65f), trim, course);
            }

            GameObject evidence = Box("PR-001 Fotografía de residuos", new Vector3(12.4f, 1.3f, 0f),
                new Vector3(0.68f, 0.5f, 0.32f), gold, course, true);
            GameObject battery = Box("Batería", new Vector3(17.4f, 1.1f, 0f),
                new Vector3(0.38f, 0.65f, 0.38f), blue, course, true);
            GameObject guard = Box("Guardia patrullero", new Vector3(25.4f, 0.91f, 0f),
                new Vector3(0.72f, 1.52f, 0.72f), trim, course, true);
            Decoration("Visor", new Vector3(25.4f, 1.38f, -0.37f),
                new Vector3(0.66f, 0.17f, 0.08f), shadow, guard.transform);

            GameObject exit = Box("Plataforma de extracción", new Vector3(30.0f, 1.03f, 0f),
                new Vector3(1.6f, 1.76f, 2.4f), null, course, true);
            Decoration("Base", new Vector3(30f, 0.25f, 0f),
                new Vector3(1.8f, 0.2f, 2.55f), green, exit.transform);
            Decoration("Baliza izquierda", new Vector3(29.2f, 1.13f, 0.85f),
                new Vector3(0.16f, 1.96f, 0.16f), green, exit.transform);
            Decoration("Baliza derecha", new Vector3(30.8f, 1.13f, 0.85f),
                new Vector3(0.16f, 1.96f, 0.16f), green, exit.transform);
            Decoration("Señal de extracción", new Vector3(30f, 2.03f, 0.85f),
                new Vector3(1.85f, 0.24f, 0.22f), green, exit.transform);

            GameObject player = new GameObject("El Mensajero");
            player.transform.position = new Vector3(0f, 0.06f, 0f);
            var controller = player.AddComponent<CharacterController>();
            controller.radius = 0.34f;
            controller.height = 1.58f;
            controller.center = new Vector3(0f, 0.79f, 0f);
            controller.stepOffset = 0.18f;
            controller.skinWidth = 0.04f;
            Decoration("Torso", new Vector3(0f, 0.93f, 0f),
                new Vector3(0.55f, 0.72f, 0.48f), navy, player.transform);
            Decoration("Cabeza", new Vector3(0f, 1.46f, 0f),
                new Vector3(0.42f, 0.39f, 0.40f), stone, player.transform);
            Decoration("Mochila", new Vector3(-0.30f, 0.94f, -0.12f),
                new Vector3(0.21f, 0.52f, 0.50f), gold, player.transform);
            Decoration("Botas", new Vector3(0f, 0.32f, 0f),
                new Vector3(0.54f, 0.42f, 0.42f), shadow, player.transform);

            GameObject cameraObject = new GameObject("Cámara lateral", typeof(Camera), typeof(AudioListener));
            cameraObject.tag = "MainCamera";
            cameraObject.transform.SetPositionAndRotation(new Vector3(6f, 5.4f, -16f), Quaternion.Euler(12f, 0f, 0f));
            var camera = cameraObject.GetComponent<Camera>();
            camera.orthographic = true;
            camera.orthographicSize = 5.3f;
            camera.clearFlags = CameraClearFlags.SolidColor;
            camera.backgroundColor = new Color(0.78f, 0.57f, 0.51f);

            GameObject sunObject = new GameObject("Sol", typeof(Light));
            sunObject.transform.rotation = Quaternion.Euler(37f, -29f, 0f);
            var sun = sunObject.GetComponent<Light>();
            sun.type = LightType.Directional;
            sun.color = new Color(1f, 0.88f, 0.76f);
            sun.intensity = 1.2f;
            sun.shadows = LightShadows.Soft;

            var prototype = player.AddComponent<AzoteasPrototype>();
            prototype.cameraRig = cameraObject.transform;
            prototype.evidence = evidence.GetComponent<Collider>();
            prototype.battery = battery.GetComponent<Collider>();
            prototype.extraction = exit.GetComponent<Collider>();
            prototype.guard = guard.GetComponent<Collider>();

            if (!EditorSceneManager.SaveScene(scene, ScenePath))
                throw new IOException("No se pudo guardar la escena en " + ScenePath);

            AssetDatabase.SaveAssets();
            Selection.activeGameObject = player;
        }

        private static void Roof(string name, float x, float width, float top, Material stone, Material trim, Transform parent)
        {
            Box(name, new Vector3(x, top - 3f, 0f), new Vector3(width, 6f, 3.7f), stone, parent);
            Decoration("Cornisa", new Vector3(x, top - 0.25f, -1.85f),
                new Vector3(width + 0.12f, 0.32f, 0.23f), trim, parent);
        }

        private static Material MakeMaterial(string name, Color color)
        {
            string path = Root + "/Materials/" + name + ".mat";
            var existing = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (existing != null)
                return existing;

            string shaderName = GraphicsSettings.currentRenderPipeline == null
                ? "Standard" : "Universal Render Pipeline/Lit";
            var shader = Shader.Find(shaderName) ?? Shader.Find("Standard");
            var material = new Material(shader) { color = color };
            AssetDatabase.CreateAsset(material, path);
            return material;
        }

        private static void Decoration(string name, Vector3 center, Vector3 size, Material material, Transform parent)
        {
            GameObject decoration = Box(name, center, size, material, parent);
            Object.DestroyImmediate(decoration.GetComponent<Collider>());
        }

        private static GameObject Box(string name, Vector3 center, Vector3 size, Material material,
            Transform parent, bool trigger = false)
        {
            // Keep an unscaled parent so child decorations retain their world sizes.
            GameObject box = new GameObject(name);
            box.transform.SetParent(parent);
            box.transform.position = center;
            var collider = box.AddComponent<BoxCollider>();
            collider.size = size;
            collider.isTrigger = trigger;
            if (material != null)
            {
                GameObject mesh = GameObject.CreatePrimitive(PrimitiveType.Cube);
                mesh.name = "Malla";
                mesh.transform.SetParent(box.transform, false);
                mesh.transform.localScale = size;
                mesh.GetComponent<Renderer>().sharedMaterial = material;
                Object.DestroyImmediate(mesh.GetComponent<Collider>());
            }
            return box;
        }
    }
}
