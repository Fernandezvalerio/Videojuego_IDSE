using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace FugaDelMisti
{
    public sealed class AmbientacionCampana : MonoBehaviour
    {
        private readonly List<Object> recursos = new();

        internal static void Instalar(MonoBehaviour jugador, int nivel, float extremo)
        {
            if (jugador.gameObject.scene.name != RutaCampana.Escena(nivel)) return;

            var grupo = new GameObject("Continuidad del escenario");
            UnityEngine.SceneManagement.SceneManager.MoveGameObjectToScene(grupo, jugador.gameObject.scene);
            var ambientacion = grupo.AddComponent<AmbientacionCampana>();
            ambientacion.Construir(nivel, extremo);
        }

        private void Construir(int nivel, float extremo)
        {
            Shader lit = Shader.Find("Universal Render Pipeline/Lit");
            if (!lit) return;

            bool tunel = nivel == 3 || nivel == 5;
            bool industrial = nivel == 7 || nivel == 8 || nivel == 11;
            bool noche = nivel == 2 || nivel == 4 || nivel == 12;
            var textura = Patron(tunel || industrial);
            var piedra = Material(lit, textura, tunel ? new Color(0.42f, 0.49f, 0.51f) :
                industrial ? new Color(0.34f, 0.42f, 0.45f) :
                noche ? new Color(0.32f, 0.37f, 0.43f) : new Color(0.57f, 0.47f, 0.42f));
            var acero = Material(lit, textura, tunel ? new Color(0.25f, 0.37f, 0.38f) : new Color(0.28f, 0.34f, 0.39f));
            var cobre = Material(lit, null, new Color(0.64f, 0.34f, 0.18f));
            var luz = Material(lit, null, new Color(0.99f, 0.71f, 0.34f));
            luz.EnableKeyword("_EMISSION");
            luz.SetColor("_EmissionColor", new Color(0.90f, 0.49f, 0.13f));

            const float inicio = -31f;
            float fin = extremo + 32f;
            if (tunel || industrial)
            {
                var agua = Material(lit, textura, new Color(0.18f, 0.37f, 0.42f));
                agua.SetFloat("_Smoothness", .64f);
                IntegrarPanelesOriginales(agua, inicio, fin);
                var conjunto = new Tramo(this, "Bóveda y galería de servicio", piedra, acero, cobre, luz);
                float techo = industrial ? 7.7f : 6.5f;
                const float atras = 8.3f;
                const float frente = -3.4f;
                conjunto.Caja(0, new Vector3((inicio + fin) * 0.5f, 0f, atras + 0.15f),
                    new Vector3(fin - inicio, 13.4f, 0.5f));
                conjunto.Caja(0, new Vector3((inicio + fin) * 0.5f, -6.15f, 2.6f),
                    new Vector3(fin - inicio, 1.0f, 13f));
                const int lados = 10;
                for (int i = 0; i < lados; i++)
                {
                    Vector2 a = Arco(techo, frente, atras, i / (float)lados);
                    Vector2 b = Arco(techo, frente, atras, (i + 1f) / lados);
                    conjunto.Cara(0, new Vector3(inicio, a.x, a.y), new Vector3(fin, a.x, a.y),
                        new Vector3(fin, b.x, b.y), new Vector3(inicio, b.x, b.y), Vector3.down);
                }

                for (float x = inicio + 3; x < fin; x += industrial ? 8f : 6f)
                {
                    conjunto.Caja(1, new Vector3(x, -0.65f, atras - .55f), new Vector3(.44f, 10.7f, 1.0f));
                    for (int i = 0; i < lados; i++)
                    {
                        Vector2 a = Arco(techo, frente, atras, i / (float)lados);
                        Vector2 b = Arco(techo, frente, atras, (i + 1f) / lados);
                        conjunto.Viga(1, new Vector3(x, a.x - .10f, a.y),
                            new Vector3(x, b.x - .10f, b.y), .28f);
                    }
                    conjunto.Caja(1, new Vector3(x + 1.45f, 4.15f, 1.48f), new Vector3(.89f, .50f, .39f));
                    conjunto.Caja(3, new Vector3(x + 1.45f, 4.13f, 1.26f), new Vector3(.64f, .25f, .055f));
                    conjunto.Caja(1, new Vector3(x, 4.8f, 1.67f), new Vector3(.22f, 1.65f, .23f));
                    conjunto.Caja(1, new Vector3(x, -0.4f, 3.65f), new Vector3(.56f, 8.2f, .63f));
                    conjunto.Caja(1, new Vector3(x + 2.05f, 2.22f, 5.12f), new Vector3(2.5f, 1.9f, .20f));
                    conjunto.Caja(0, new Vector3(x + 2.05f, 2.22f, 4.98f), new Vector3(2.05f, 1.48f, .15f));
                    for (int rejilla = 0; rejilla < 4; rejilla++)
                        conjunto.Caja(1, new Vector3(x + 2.05f, 1.7f + rejilla * .32f, 4.86f),
                            new Vector3(1.9f, .085f, .12f));
                    conjunto.Caja(0, new Vector3(x, -3.85f, .92f), new Vector3(1.2f, 4.2f, 2.35f));
                }
                for (int i = 0; i < 3; i++)
                {
                    float y = 4.62f + i * .36f;
                    conjunto.Caja(i == 1 ? 2 : 1, new Vector3((inicio + fin) * .5f, y, 1.82f + i * .21f),
                        new Vector3(fin - inicio, .16f, .22f));
                }
                conjunto.Caja(1, new Vector3((inicio + fin) * .5f, .9f, 3.8f),
                    new Vector3(fin - inicio, .27f, .22f));
                conjunto.Caja(2, new Vector3((inicio + fin) * .5f, 1.26f, 3.82f),
                    new Vector3(fin - inicio, .13f, .15f));
                conjunto.Publicar();
            }
            else
            {
                var conjunto = new Tramo(this, "Cimientos y paisaje de transición", piedra, acero, cobre, luz);
                for (float x = inicio; x < fin; x += 6.3f)
                {
                    float subida = nivel == 10 ? Mathf.Clamp01(x / 90f) * 13f : nivel == 9 ? Mathf.Clamp01(x / 103f) * 3f : 0f;
                    float escala = 1f + Mathf.Abs(Mathf.Sin(x * 0.63f)) * 2.6f;
                    conjunto.Caja(0, new Vector3(x, -7.3f + subida, 6.0f), new Vector3(6.4f, 5.4f, 8.5f));
                    conjunto.Caja(0, new Vector3(x - 1.35f, -5.1f + subida + escala * .35f, 4.15f),
                        new Vector3(2.65f, 3.1f + escala, 2.5f));
                    conjunto.Viga(1, new Vector3(x - 2.5f, -5.8f + subida, 3f),
                        new Vector3(x + .8f, -3.05f + subida, 3f), .20f);
                    conjunto.Caja(1, new Vector3(x + 2.2f, -6.0f + subida, 5.2f), new Vector3(.43f, 4.4f, 2f));
                    if (nivel <= 6)
                        conjunto.Caja(2, new Vector3(x - 1.4f, -2.9f + subida + escala * .85f, 3.6f),
                            new Vector3(2.88f, .17f, 1.15f));
                }
                conjunto.Publicar();
            }
        }

        private void IntegrarPanelesOriginales(Material agua, float inicio, float fin)
        {
            foreach (var root in gameObject.scene.GetRootGameObjects())
            foreach (var renderer in root.GetComponentsInChildren<MeshRenderer>())
            {
                if (renderer.name == "Canal de agua" && !renderer.GetComponent<Collider>())
                {
                    renderer.sharedMaterial = agua;
                    Transform superficie = renderer.transform;
                    Vector3 escala = superficie.localScale;
                    escala.x *= (fin - inicio) / Mathf.Max(0.01f, renderer.bounds.size.x);
                    superficie.localScale = escala;
                    Vector3 centro = superficie.position;
                    centro.x = (inicio + fin) * .5f;
                    superficie.position = centro;
                    continue;
                }

                Transform actual = renderer.transform;
                while (actual && !actual.name.StartsWith("GaleriaTuberias", System.StringComparison.Ordinal))
                    actual = actual.parent;
                if (!actual) continue;

                foreach (Material material in renderer.sharedMaterials)
                {
                    if (!material || !material.name.StartsWith("Hormig", System.StringComparison.OrdinalIgnoreCase))
                        continue;
                    renderer.enabled = false;
                    break;
                }
            }
        }

        private static Vector2 Arco(float altura, float frente, float atras, float t)
        {
            float angulo = t * Mathf.PI;
            return new Vector2(altura - 1.42f + Mathf.Sin(angulo) * 1.42f,
                Mathf.Lerp(frente, atras, (1f - Mathf.Cos(angulo)) * 0.5f));
        }

        private Material Material(Shader shader, Texture2D textura, Color color)
        {
            var material = new Material(shader) { color = color, mainTexture = textura };
            material.SetFloat("_Smoothness", .21f);
            recursos.Add(material);
            return material;
        }

        private Texture2D Patron(bool industrial)
        {
            const int ancho = 64;
            var textura = new Texture2D(ancho, ancho) { wrapMode = TextureWrapMode.Repeat, filterMode = FilterMode.Bilinear };
            var pixeles = new Color[ancho * ancho];
            for (int y = 0; y < ancho; y++)
            for (int x = 0; x < ancho; x++)
            {
                float ruido = Mathf.PerlinNoise(x * .19f, y * .19f);
                bool junta = industrial && (y % 32 <= 1 || (x + (y / 32) * 16) % 32 <= 1);
                float valor = junta ? .47f : .70f + ruido * .24f;
                pixeles[y * ancho + x] = new Color(valor, valor, valor, 1f);
            }
            textura.SetPixels(pixeles);
            textura.Apply(true, true);
            recursos.Add(textura);
            return textura;
        }

        private void OnDestroy()
        {
            foreach (var recurso in recursos)
                if (recurso) Destroy(recurso);
        }

        private sealed class Tramo
        {
            private readonly AmbientacionCampana padre;
            private readonly string nombre;
            private readonly Material[] materiales;
            private readonly List<Vector3> vertices = new();
            private readonly List<Vector2> uv = new();
            private readonly List<int>[] indices;

            internal Tramo(AmbientacionCampana padre, string nombre, params Material[] materiales)
            {
                this.padre = padre;
                this.nombre = nombre;
                this.materiales = materiales;
                indices = new List<int>[materiales.Length];
                for (int i = 0; i < materiales.Length; i++) indices[i] = new List<int>();
            }

            internal void Cara(int material, Vector3 a, Vector3 b, Vector3 c, Vector3 d, Vector3 normal)
            {
                int n = vertices.Count;
                vertices.AddRange(new[] { a, b, c, d });
                Vector3 u = (b - a).normalized;
                Vector3 v = Vector3.Cross(normal, u).normalized;
                foreach (Vector3 p in new[] { a, b, c, d })
                    uv.Add(new Vector2(Vector3.Dot(p, u), Vector3.Dot(p, v)) * .65f);
                indices[material].AddRange(Vector3.Dot(Vector3.Cross(b - a, c - a), normal) >= 0f
                    ? new[] { n, n + 1, n + 2, n, n + 2, n + 3 }
                    : new[] { n, n + 2, n + 1, n, n + 3, n + 2 });
            }

            internal void Viga(int material, Vector3 desde, Vector3 hasta, float grosor)
            {
                Caja(material, (desde + hasta) * .5f, new Vector3(grosor, Vector3.Distance(desde, hasta), grosor),
                    Quaternion.FromToRotation(Vector3.up, hasta - desde));
            }

            internal void Caja(int material, Vector3 centro, Vector3 escala) =>
                Caja(material, centro, escala, Quaternion.identity);

            private void Caja(int material, Vector3 centro, Vector3 escala, Quaternion rotacion)
            {
                Vector3 x = rotacion * Vector3.right * escala.x * .5f;
                Vector3 y = rotacion * Vector3.up * escala.y * .5f;
                Vector3 z = rotacion * Vector3.forward * escala.z * .5f;
                Lado(x, y, z); Lado(-x, y, z);
                Lado(y, x, z); Lado(-y, x, z);
                Lado(z, x, y); Lado(-z, x, y);
                void Lado(Vector3 normal, Vector3 a, Vector3 b)
                {
                    Vector3 p = centro + normal;
                    Cara(material, p - a - b, p + a - b, p + a + b, p - a + b, normal.normalized);
                }
            }

            internal void Publicar()
            {
                var malla = new Mesh { name = nombre, subMeshCount = materiales.Length };
                malla.SetVertices(vertices);
                malla.SetUVs(0, uv);
                for (int i = 0; i < materiales.Length; i++) malla.SetTriangles(indices[i], i);
                malla.RecalculateNormals();
                malla.RecalculateBounds();
                padre.recursos.Add(malla);
                var grupo = new GameObject(nombre, typeof(MeshFilter), typeof(MeshRenderer));
                grupo.transform.SetParent(padre.transform, false);
                grupo.GetComponent<MeshFilter>().sharedMesh = malla;
                var render = grupo.GetComponent<MeshRenderer>();
                render.sharedMaterials = materiales;
                render.shadowCastingMode = ShadowCastingMode.Off;
            }
        }
    }
}
