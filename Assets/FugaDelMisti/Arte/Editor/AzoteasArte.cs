using System;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace FugaDelMisti
{
    public static class AzoteasArte
    {
        const string Ruta = "Assets/FugaDelMisti/Arte/Modelos/";
        const string Destino = "Assets/FugaDelMisti/Scenes/Prototipos/AzoteasCentroI_Arte.unity";

        [MenuItem("Fuga del Misti/Abrir nivel 1 con modelos 3D")]
        public static void Abrir()
        {
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
            if (AssetDatabase.LoadAssetAtPath<SceneAsset>(Destino))
            {
                EditorSceneManager.OpenScene(Destino);
                return;
            }
            CreateAzoteasScene.CreateOrOpen();
            var baseScene = SceneManager.GetActiveScene();
            var juego = UnityEngine.Object.FindFirstObjectByType<AzoteasPrototype>();
            if (!juego || baseScene.name != "AzoteasCentroI")
                throw new InvalidOperationException("Abre primero AzoteasCentroI.");
            // All edits happen in memory. Save the decorated scene to its own path.
            Personaje(juego.transform, juego, false);
            Personaje(juego.guard.transform, juego, true);
            Sustituir(juego.evidence.transform, "Fotografia", Vector3.zero);
            Sustituir(juego.battery.transform, "Bateria", Vector3.zero);
            Sustituir(juego.extraction.transform, "Extraccion", Vector3.down * .88f);
            Transform fondo = GameObject.Find("Ciudad de fondo").transform;
            fondo.Find("Silueta del Misti").gameObject.SetActive(false);
            Modelo("Misti", fondo, new Vector3(20f, 1f, 32f));
            foreach (float centro in new[]{3f,14f,26.4f})
            {
                float alto = centro == 14f ? .55f : centro == 3f ? 0f : .15f;
                int cantidad = centro > 20f ? 5 : 4;
                float ancho = centro > 20f ? 11.4f : 9f;
                for(int i = 0; i < cantidad; i++)
                {
                    float x = centro - ancho/2f + (i+.5f)*ancho/cantidad;
                    var arco = Modelo("Arcada", fondo,new Vector3(x,alto-1.83f,-1.93f));
                    arco.transform.localScale = new Vector3(ancho/cantidad/2.51f,1f,1f);
                }
                Modelo("Tanque", fondo,new Vector3(centro+1.4f,alto,1.23f));
            }
            if (!EditorSceneManager.SaveScene(baseScene, Destino))
                throw new InvalidOperationException("No se pudo guardar la escena artística.");
        }

        static GameObject Modelo(string nombre, Transform padre, Vector3 posicion)
        {
            var asset = AssetDatabase.LoadAssetAtPath<GameObject>(Ruta + nombre + ".fbx");
            var visual = (GameObject)PrefabUtility.InstantiatePrefab(asset,padre);
            visual.transform.localPosition = posicion;
            string referencia = nombre == "Arcada" ? "Vano" : nombre == "Fotografia" ? "Imagen" : null;
            if (referencia != null)
            {
                var frente = visual.GetComponentsInChildren<Renderer>().FirstOrDefault(r=>r.name.StartsWith(referencia));
                if (frente != null && frente.bounds.center.z > visual.transform.position.z)
                    visual.transform.Rotate(0f,180f,0f);
            }
            return visual;
        }

        static GameObject Sustituir(Transform padre,string nombre,Vector3 posicion)
        {
            foreach (Transform hijo in padre)
                hijo.gameObject.SetActive(false);
            return Modelo(nombre,padre,posicion);
        }

        static void Personaje(Transform padre,AzoteasPrototype juego,bool guardia)
        {
            string nombre = guardia ? "Guardia" : "Mensajero";
            var ruta = Ruta + nombre + ".fbx";
            var importer = (ModelImporter)AssetImporter.GetAtPath(ruta);
            if (importer.animationType != ModelImporterAnimationType.Legacy)
            {
                importer.animationType = ModelImporterAnimationType.Legacy;
                importer.SaveAndReimport();
            }
            var obj = Sustituir(padre,nombre,guardia ? Vector3.down*.76f : Vector3.zero);
            var anim = obj.GetComponent<Animation>() ?? obj.AddComponent<Animation>();
            anim.playAutomatically = false;
            var clips = AssetDatabase.LoadAllAssetsAtPath(ruta).OfType<AnimationClip>().ToArray();
            foreach(string nombreClip in new[]{"Reposo","Carrera","Salto","Caida","Impulso","Aterrizaje"})
            {
                var clip = clips.First(c=>!c.name.StartsWith("__") && c.name.EndsWith(nombreClip,StringComparison.OrdinalIgnoreCase));
                anim.AddClip(clip,nombreClip);
                anim[nombreClip].wrapMode = WrapMode.Loop;
            }
            var visual = obj.AddComponent<MovimientoVisual>();
            visual.juego = juego;
            visual.guardia = guardia;
            var nariz = obj.GetComponentsInChildren<Renderer>().FirstOrDefault(r=>r.name.StartsWith("Nariz"));
            if (nariz != null)
            {
                Vector3 frente = obj.transform.InverseTransformPoint(nariz.bounds.center);
                visual.giroDerecha = 90f - Mathf.Atan2(frente.x,frente.z)*Mathf.Rad2Deg;
            }
            visual.animacion = anim;
        }
    }
}
