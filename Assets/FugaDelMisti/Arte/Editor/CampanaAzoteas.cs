using System;
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace FugaDelMisti
{
    public static class CampanaAzoteas
    {
        const string Arte = "Assets/FugaDelMisti/Arte/";
        const string Escenas = "Assets/FugaDelMisti/Scenes/Prototipos/";
        const string Uno = Escenas + "AzoteasCentroI_Arte.unity";
        const string Dos = Escenas + "AzoteasCentroII.unity";
        const string Tres = Escenas + "TunelesAguaI.unity";

        [MenuItem("Fuga del Misti/Campaña/Preparar tres niveles y abrir nivel 1")]
        public static void Preparar()
        {
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
            AzoteasArte.Abrir();
            if (UnityEngine.SceneManagement.SceneManager.GetActiveScene().path != Uno) return;
            Perfil("Mensajero");
            Perfil("Guardia");
            Crear(Dos, 2);
            Crear(Tres, 3);
            var lista = EditorBuildSettings.scenes.ToList();
            foreach (string ruta in new[]{Uno, Dos, Tres})
            {
                string ilustrada = RutaCampana.CarpetaNiveles + "/" + System.IO.Path.GetFileName(ruta);
                if (lista.Any(e => e.enabled && e.path == ilustrada)) continue;
                var item = lista.Find(e => e.path == ruta);
                if (item == null) lista.Add(new EditorBuildSettingsScene(ruta, true));
                else item.enabled = true;
            }
            EditorBuildSettings.scenes = lista.ToArray();
            EditorSceneManager.OpenScene(Uno);
        }

        static void Perfil(string personaje)
        {
            if (!AssetDatabase.IsValidFolder(Arte + "Resources"))
                AssetDatabase.CreateFolder(Arte.TrimEnd('/'), "Resources");
            string ruta = Arte+"Resources/Movimiento"+personaje+".asset";
            if (AssetDatabase.LoadAssetAtPath<PerfilMovimiento>(ruta)) return;
            var clips = AssetDatabase.LoadAllAssetsAtPath(Arte+"Modelos/"+personaje+".fbx").OfType<AnimationClip>().ToArray();
            AnimationClip Clip(string nombre) => clips.First(c=>c.legacy && !c.name.StartsWith("__") && c.name.EndsWith(nombre,StringComparison.OrdinalIgnoreCase));
            var perfil = ScriptableObject.CreateInstance<PerfilMovimiento>();
            perfil.reposo=Clip("Reposo"); perfil.carrera=Clip("Carrera");
            perfil.salto=Clip("Salto"); perfil.caida=Clip("Caida");
            perfil.impulso=Clip("Impulso"); perfil.aterrizaje=Clip("Aterrizaje");
            AssetDatabase.CreateAsset(perfil,ruta);
        }

        static void Crear(string destino, int nivel)
        {
            if (AssetDatabase.LoadAssetAtPath<SceneAsset>(destino)) return;
            var escena = EditorSceneManager.OpenScene(Uno);
            var j = UnityEngine.Object.FindFirstObjectByType<AzoteasPrototype>();
            var original = GameObject.Find("Recorrido");
            Transform nuevo = new GameObject("Recorrido nivel "+nivel).transform;
            foreach (var col in new[]{j.guard,j.extraction,j.evidence,j.battery})
                col.transform.SetParent(nuevo,true);
            UnityEngine.Object.DestroyImmediate(original);
            var ciudad = GameObject.Find("Ciudad de fondo");
            if (nivel == 3) UnityEngine.Object.DestroyImmediate(ciudad);
            else
            {
                // Only distant skyline, windows and volcano belong to the new skyline.
                foreach (Transform t in ciudad.transform)
                    if (t.name.StartsWith("Arcada") || t.name.StartsWith("Tanque")) t.gameObject.SetActive(false);
            }
            j.nivel = nivel;
            if (nivel == 2) Azoteas(j,nuevo); else Tunel(j,nuevo);
            if (!EditorSceneManager.SaveScene(escena,destino)) throw new InvalidOperationException(destino);
        }

        static GameObject Modelo(string nombre, Transform parent, Vector3 local)
        {
            var asset = AssetDatabase.LoadAssetAtPath<GameObject>(Arte+"Modelos/"+nombre+".fbx");
            var obj = (GameObject)PrefabUtility.InstantiatePrefab(asset,parent);
            obj.transform.localPosition = local;
            return obj;
        }
        static GameObject Caja(string nombre,Transform p,Vector3 pos,Vector3 size,string mat,bool solida=true)
        {
            var obj=GameObject.CreatePrimitive(PrimitiveType.Cube);
            obj.name=nombre; obj.transform.SetParent(p,false); obj.transform.localPosition=pos; obj.transform.localScale=size;
            obj.GetComponent<Renderer>().sharedMaterial=AssetDatabase.LoadAssetAtPath<Material>("Assets/FugaDelMisti/Materials/"+mat+".mat");
            if (!solida) UnityEngine.Object.DestroyImmediate(obj.GetComponent<Collider>());
            return obj;
        }
        static Transform Grupo(string nombre,Transform p,Vector3 pos)
        {
            var t=new GameObject(nombre).transform;t.SetParent(p,false);t.localPosition=pos;return t;
        }

        static void Azoteas(AzoteasPrototype j,Transform p)
        {
            // Each pair is the start/end of a traversable roof.
            float[] inicio={-3,9.5f,21.5f,32.8f,43f}, fin={6,15.5f,29.5f,39f,54};
            float[] alto={0,.5f,.45f,.95f,.35f};
            for (int i=0;i<inicio.Length;i++)
            {
                float ancho=fin[i]-inicio[i], mitad=(fin[i]+inicio[i])/2;
                Caja("Azotea "+(i+1),p,new Vector3(mitad,alto[i]-2.5f,0),new Vector3(ancho,5,3.4f),"Sillar");
                int n=Mathf.CeilToInt(ancho/2.6f);
                for(int k=0;k<n;k++)
                {
                    float x=inicio[i]+(k+.5f)*ancho/n;
                    var arco=Modelo("Arcada",p,new Vector3(x,alto[i]-1.8f,-1.78f));
                    arco.transform.localScale=new Vector3(ancho/n/2.51f,1,1);
                    Modelo("Pretil",p,new Vector3(x,alto[i],1.48f)).transform.localScale=new Vector3(ancho/n/2.5f,1,1);
                }
                Modelo(i%2==0?"TermaSolar":"CasetaVentilacion",p,new Vector3(mitad,alto[i],1.06f));
            }
            // Lower maintenance platform provides a route if fuel is depleted.
            Modelo("Pasarela",p,new Vector3(18.5f,-1.05f,0));
            Caja("Colisión pasarela",p,new Vector3(18.5f,-1.20f,0),new Vector3(3,.30f,2.6f),"Ventanas").GetComponent<Renderer>().enabled=false;
            j.transform.position=new Vector3(0,.07f,0);
            j.evidence.transform.position=new Vector3(23,.99f,0);
            j.battery.transform.position=new Vector3(14,1,0);
            j.guard.transform.position=new Vector3(47,1.11f,0);
            j.extraction.transform.position=new Vector3(52,1.23f,0);
            var doc=Grupo("PR-003 Guía de transporte",p,new Vector3(36,1.55f,0));
            j.documento=doc.gameObject.AddComponent<BoxCollider>();((BoxCollider)j.documento).size=new Vector3(.86f,1,.95f);
            j.documento.isTrigger=true;Modelo("GuiaTransporte",doc,Vector3.zero);
            j.limiteCamara=51;
            j.cameraRig.GetComponent<Camera>().backgroundColor=new Color(.84f,.61f,.47f);
        }

        static void Tunel(AzoteasPrototype j,Transform p)
        {
            for(int i=0;i<16;i++)
            {
                float x=i*3f;
                Modelo("GaleriaTuberias",p,new Vector3(x,0,2));
                Modelo("Pasarela",p,new Vector3(x,0,0));
            }
            Caja("Suelo pasarela",p,new Vector3(22.5f,-.17f,0),new Vector3(48,.34f,2.75f),"Ventanas").GetComponent<Renderer>().enabled=false;
            Caja("Canal de agua",p,new Vector3(22.5f,-1.1f,-.6f),new Vector3(48,.2f,5.9f),"Bateria",false);
            j.transform.position=new Vector3(0,.07f,0);j.limiteCamara=43.5f;
            j.guard.gameObject.SetActive(false);
            j.battery.transform.position=new Vector3(7,.6f,0);
            var puerta=Grupo("Compuerta temporizada",p,new Vector3(13,0,0));
            Modelo("MarcoCompuerta",puerta,Vector3.zero);
            j.hoja=Grupo("Hoja móvil",puerta,Vector3.zero);
            Modelo("HojaCompuerta",j.hoja,Vector3.zero);
            var col=j.hoja.gameObject.AddComponent<BoxCollider>();col.center=new Vector3(0,1.4f,0);col.size=new Vector3(.46f,2.8f,2.1f);
            var salida=Grupo("Estación de purga",p,new Vector3(26,0,0));
            Modelo("ValvulaVapor",salida,Vector3.zero);
            j.avisoVapor=Caja("Advertencia intermitente",salida,new Vector3(0,2.3f,1.6f),new Vector3(.55f,.55f,.12f),"Evidencia",false).GetComponent<Renderer>();
            j.vapor=Grupo("Chorro de vapor",salida,Vector3.zero);
            for(int i=0;i<6;i++)
            {
                var nube=GameObject.CreatePrimitive(PrimitiveType.Sphere);
                nube.transform.SetParent(j.vapor,false);
                nube.transform.localPosition=new Vector3(Mathf.Sin(i)*.12f,.34f+i*.39f,0);
                nube.transform.localScale=new Vector3(.33f+i*.12f,.68f,.45f+i*.07f);
                nube.GetComponent<Renderer>().sharedMaterial=AssetDatabase.LoadAssetAtPath<Material>("Assets/FugaDelMisti/Materials/Sillar.mat");
                UnityEngine.Object.DestroyImmediate(nube.GetComponent<Collider>());
            }
            var riesgo=salida.gameObject.AddComponent<BoxCollider>();riesgo.isTrigger=true;
            riesgo.center=new Vector3(0,1.3f,0);riesgo.size=new Vector3(.92f,2.6f,1.8f);j.zonaVapor=riesgo;
            j.evidence.transform.position=new Vector3(35,.65f,0);
            foreach(Transform hijo in j.evidence.transform) hijo.gameObject.SetActive(false);
            Modelo("MuestraAgua",j.evidence.transform,Vector3.down*.23f);
            j.extraction.transform.position=new Vector3(44,.88f,0);
            j.cameraRig.GetComponent<Camera>().backgroundColor=new Color(.09f,.17f,.20f);
            RenderSettings.ambientLight=new Color(.51f,.63f,.66f);
        }
    }
}
