using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine.SceneManagement;

namespace FugaDelMisti
{
    public static class EscenasIlustradas
    {
        const string Raiz="Assets/FugaDelMisti/DireccionArte";
        const string Base="Assets/FugaDelMisti/Scenes/Prototipos";
        const string Salida=RutaCampana.CarpetaNiveles;
        static readonly string[] Nombres={"AzoteasCentroI_Arte","AzoteasCentroII","TunelesAguaI"};
        static readonly string[] Temas={"Atardecer","Noche","Galeria"};

        [Serializable] class Paisaje { public Pieza[] piezas; }
        [Serializable] class Pieza { public string nombre; public Vector3 posicion; public Superficie[] superficies; }
        [Serializable] class Superficie { public string material; public Vector3[] vertices; public int[] indices; }

        static readonly Dictionary<string,string> Pigmentos=new Dictionary<string,string>
        {
            {"Cantera","E8CBA4"},{"Marfil","FFF1CC"},{"Malva","997F9A"},{"Tinta","504559"},
            {"Bronce","A88465"},{"Cobre","AC7357"},{"Hierro","464957"},{"Pizarra","454459"},
            {"Acero","96939C"},{"Ambar","FFB04C"},{"Luz","FFE49A"},{"Basalto","343548"},
            {"Roca","595169"},{"Oxido","AE563F"},{"Agua","35768A"},{"Espuma","B2D6D8"}
        };

        [MenuItem("Fuga del Misti/Dirección de arte/Instalar y abrir campaña ilustrada")]
        public static void Instalar()
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode || !EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
            if (Nombres.Any(n=>!AssetDatabase.LoadAssetAtPath<SceneAsset>(Ruta(Base,n)))) CampanaAzoteas.Preparar();
            if (Nombres.Any(n=>!AssetDatabase.LoadAssetAtPath<SceneAsset>(Ruta(Base,n))))
            {
                Debug.LogWarning("Completa primero Fuga del Misti > Campaña > Preparar tres niveles y abrir nivel 1."); return;
            }
            Carpeta(Salida);
            for(int i=0;i<Nombres.Length;i++)
            {
                string destino=Ruta(Salida,Nombres[i]);
                if (AssetDatabase.LoadAssetAtPath<SceneAsset>(destino)) continue;
                var escena=EditorSceneManager.OpenScene(Ruta(Base,Nombres[i]));
                var juego=UnityEngine.Object.FindFirstObjectByType<AzoteasPrototype>();
                if (!juego || !juego.cameraRig) throw new InvalidOperationException("Falta el controlador o su cámara en "+escena.name);
                Decorar(juego,i);
                if (!EditorSceneManager.SaveScene(escena,destino)) throw new IOException(destino);
            }
            Elegir(Salida);
        }

        [MenuItem("Fuga del Misti/Dirección de arte/Volver a la campaña anterior")]
        public static void Restaurar()
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode || !EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
            if (Nombres.All(n=>AssetDatabase.LoadAssetAtPath<SceneAsset>(Ruta(Base,n)))) Elegir(Base);
        }

        static string Ruta(string carpeta,string n)=>carpeta+"/"+n+".unity";
        static void Carpeta(string p)
        {
            if (AssetDatabase.IsValidFolder(p)) return;
            string padre=p.Substring(0,p.LastIndexOf('/'));
            Carpeta(padre);
            AssetDatabase.CreateFolder(padre,p.Substring(p.LastIndexOf('/')+1));
        }
        static void Elegir(string carpeta)
        {
            var lista=EditorBuildSettings.scenes.ToList();
            for(int i=0;i<Nombres.Length;i++)
            {
                string anterior=Ruta(Base,Nombres[i]), alternativa=Ruta(Salida,Nombres[i]);
                int pos=lista.FindIndex(e=>e.path==anterior || e.path==alternativa);
                lista.RemoveAll(e=>e.path==anterior || e.path==alternativa);
                lista.Insert(pos<0?lista.Count:Math.Min(pos,lista.Count),new EditorBuildSettingsScene(Ruta(carpeta,Nombres[i]),true));
            }
            EditorBuildSettings.scenes=lista.ToArray();
            AssetDatabase.SaveAssets();
            EditorSceneManager.OpenScene(Ruta(carpeta,Nombres[0]));
        }

        static Color ColorHex(string s)
        {
            ColorUtility.TryParseHtmlString("#"+s,out var c);return c;
        }

        static void Decorar(AzoteasPrototype j,int nivel)
        {
            string tema=Temas[nivel], almacen=Raiz+"/Recursos/"+tema;
            Carpeta(almacen);
            var modelo=AssetDatabase.LoadAssetAtPath<TextAsset>(Raiz+"/Datos/"+tema+".json");
            var datos=JsonUtility.FromJson<Paisaje>(modelo.text);
            var conservar=new List<Transform>{j.transform,j.guard.transform,j.extraction.transform,j.evidence.transform,j.battery.transform};
            if(j.documento) conservar.Add(j.documento.transform);
            if(j.hoja) conservar.Add(j.hoja.parent);
            if(j.vapor) conservar.Add(j.vapor.parent);
            foreach(var raiz in j.gameObject.scene.GetRootGameObjects())
            foreach(var r in raiz.GetComponentsInChildren<Renderer>(true))
                if (!conservar.Any(t=>r.transform.IsChildOf(t))) r.enabled=false;
            var decorado=new GameObject("Dirección de arte · "+tema);
            var shader=AssetDatabase.LoadAssetAtPath<Shader>(Raiz+"/RelieveMisti.shader");
            if(!shader) throw new InvalidOperationException("Falta RelieveMisti.shader");
            Material Pigmento(string color)
            {
                string path=almacen+"/"+color+".mat";
                var mat=AssetDatabase.LoadAssetAtPath<Material>(path);
                if(mat) return mat;
                mat=new Material(shader);mat.SetColor("_Color",ColorHex(Pigmentos[color]));
                mat.SetColor("_Sombra",ColorHex(nivel==0?"A88BAD":"76758E"));
                mat.SetColor("_Luz",ColorHex(nivel==0?"FFF3D9":"D6CAAD"));
                mat.SetFloat("_Entorno",nivel);mat.SetFloat("_Brillo",color=="Luz"||color=="Ambar"?1f:0f);
                AssetDatabase.CreateAsset(mat,path);return mat;
            }
            int id=0;
            foreach(var pieza in datos.piezas)
            {
                string ruta=almacen+"/Pieza"+(++id).ToString("D2")+".asset";
                var malla=AssetDatabase.LoadAssetAtPath<Mesh>(ruta);
                if(!malla)
                {
                    malla=new Mesh {name=pieza.nombre,indexFormat=IndexFormat.UInt32};
                    malla.vertices=pieza.superficies.SelectMany(s=>s.vertices).ToArray();
                    malla.subMeshCount=pieza.superficies.Length;
                    int baseVert=0;
                    for(int k=0;k<pieza.superficies.Length;k++)
                    {
                        var s=pieza.superficies[k];malla.SetTriangles(s.indices,k,false,baseVert);baseVert+=s.vertices.Length;
                    }
                    malla.RecalculateNormals();malla.RecalculateBounds();
                    AssetDatabase.CreateAsset(malla,ruta);
                }
                var obj=new GameObject(pieza.nombre,typeof(MeshFilter),typeof(MeshRenderer));
                obj.transform.SetParent(decorado.transform,false);obj.transform.localPosition=pieza.posicion;
                obj.GetComponent<MeshFilter>().sharedMesh=malla;
                obj.GetComponent<MeshRenderer>().sharedMaterials=pieza.superficies.Select(s=>Pigmento(s.material)).ToArray();
            }
            if(nivel>0)
            {
                float[] xs=nivel==2 ? new[]{5.6f,17.6f,29.6f,41.6f} : new[]{1.5f,12.5f,25.5f,35.9f,48.5f};
                foreach(float x in xs)
                {
                    var baliza=new GameObject("Iluminación ámbar");
                    baliza.transform.SetParent(decorado.transform,false);
                    baliza.transform.localPosition=new Vector3(x,1.95f,1.2f);
                    var l=baliza.AddComponent<Light>();
                    l.type=LightType.Point;l.color=ColorHex("FFAD61");l.range=4.4f;l.intensity=1.6f;
                    l.shadows=LightShadows.None;
                }
            }
            var cam=j.cameraRig.GetComponent<Camera>();
            cam.orthographicSize=nivel==2?5.25f:5.5f;
            var sol=RenderSettings.sun;
            if(!sol) sol=UnityEngine.Object.FindObjectsByType<Light>(FindObjectsSortMode.None).FirstOrDefault(l=>l.type==LightType.Directional);
            if(sol)
            {
                sol.color=ColorHex(nivel==0?"FFF0D5":nivel==1?"DEE2FF":"FFD29D");
                sol.intensity=nivel==0?1.12f:.90f;
            }
            RenderSettings.ambientMode=AmbientMode.Flat;
            RenderSettings.ambientLight=ColorHex(nivel==0?"BDAFC1":"9297AD");
            var fondo=GameObject.CreatePrimitive(PrimitiveType.Quad);
            fondo.name="Panorama en profundidad";UnityEngine.Object.DestroyImmediate(fondo.GetComponent<Collider>());
            fondo.transform.SetParent(decorado.transform,false);
            var tex=AssetDatabase.LoadAssetAtPath<Texture2D>(Raiz+"/Panoramas/"+tema+".jpg");
            string matRuta=almacen+"/Panorama.mat";
            var papel=AssetDatabase.LoadAssetAtPath<Material>(matRuta);
            if(!papel)
            {
                Shader plano=Shader.Find("Universal Render Pipeline/Unlit")??Shader.Find("Unlit/Texture");
                if (GraphicsSettings.currentRenderPipeline==null) plano=Shader.Find("Unlit/Texture");
                papel=new Material(plano);
                if (papel.HasProperty("_BaseMap")) papel.SetTexture("_BaseMap",tex);
                if (papel.HasProperty("_MainTex")) papel.SetTexture("_MainTex",tex);
                if (papel.HasProperty("_BaseColor")) papel.SetColor("_BaseColor",ColorHex(nivel==2?"AAA5A5":"FFFFFF"));
                AssetDatabase.CreateAsset(papel,matRuta);
            }
            var renderer=fondo.GetComponent<MeshRenderer>();renderer.sharedMaterial=papel;
            renderer.shadowCastingMode=ShadowCastingMode.Off;renderer.receiveShadows=false;
            var panorama=fondo.AddComponent<PanoramaMisti>();panorama.camara=cam;panorama.finX=j.limiteCamara;
            panorama.ampliacion=nivel==2?1.12f:1.37f;panorama.altura=nivel==2?0f:-.16f;
            panorama.Ajustar();
        }
    }
}
