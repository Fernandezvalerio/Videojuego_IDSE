using System.Collections.Generic;
using UnityEngine;

namespace FugaDelMisti.NivelesFinales
{
    public enum TipoSonidoFinal
    {
        Salto,
        Propulsor,
        Ataque,
        Impacto,
        Prueba,
        Bateria,
        DronAlerta,
        JefeGolpe,
        Extraccion,
        Transmision
    }

    public sealed class AudioSinteticoFinal : MonoBehaviour
    {
        private AudioSource fuente;
        private readonly Dictionary<TipoSonidoFinal, AudioClip> clips = new Dictionary<TipoSonidoFinal, AudioClip>();
        private float volumen = 0.7f;

        public float Volumen
        {
            get => volumen;
            set
            {
                volumen = Mathf.Clamp01(value);
                PlayerPrefs.SetFloat("FugaDelMisti.Volumen", volumen);
            }
        }

        private void Awake()
        {
            volumen = PlayerPrefs.GetFloat("FugaDelMisti.Volumen", 0.7f);
            fuente = gameObject.GetComponent<AudioSource>();
            if (!fuente) fuente = gameObject.AddComponent<AudioSource>();
            fuente.playOnAwake = false;
            fuente.spatialBlend = 0f;

            clips[TipoSonidoFinal.Salto] = CrearTono("SFX_Salto", 0.14f, 260f, 520f, 0.25f, false);
            clips[TipoSonidoFinal.Propulsor] = CrearRuido("SFX_Propulsor", 0.24f, 0.22f, true);
            clips[TipoSonidoFinal.Ataque] = CrearRuido("SFX_Ataque", 0.13f, 0.28f, false);
            clips[TipoSonidoFinal.Impacto] = CrearTono("SFX_Impacto", 0.20f, 180f, 70f, 0.35f, true);
            clips[TipoSonidoFinal.Prueba] = CrearAcorde("SFX_Prueba", 0.32f, 587.33f, 880f, 0.28f);
            clips[TipoSonidoFinal.Bateria] = CrearTono("SFX_Bateria", 0.22f, 440f, 920f, 0.26f, false);
            clips[TipoSonidoFinal.DronAlerta] = CrearTono("SFX_Dron", 0.16f, 980f, 1180f, 0.18f, false);
            clips[TipoSonidoFinal.JefeGolpe] = CrearTono("SFX_JefeGolpe", 0.18f, 220f, 110f, 0.36f, true);
            clips[TipoSonidoFinal.Extraccion] = CrearAcorde("SFX_Extraccion", 0.55f, 440f, 659.25f, 0.32f);
            clips[TipoSonidoFinal.Transmision] = CrearAcorde("SFX_Transmision", 0.65f, 523.25f, 1046.5f, 0.30f);
        }

        public void Reproducir(TipoSonidoFinal tipo, float escala = 1f)
        {
            if (!fuente || volumen <= 0.001f) return;
            if (clips.TryGetValue(tipo, out var clip) && clip != null)
                fuente.PlayOneShot(clip, Mathf.Clamp01(volumen * escala));
        }

        private static AudioClip CrearTono(string nombre, float duracion, float freqIni, float freqFin, float amp, bool cuadrada)
        {
            const int sr = 22050;
            int muestras = Mathf.Max(1, Mathf.RoundToInt(duracion * sr));
            float[] datos = new float[muestras];
            float fase = 0f;
            for (int i = 0; i < muestras; i++)
            {
                float t = i / (float)muestras;
                float freq = Mathf.Lerp(freqIni, freqFin, t);
                fase += freq / sr;
                float onda = Mathf.Sin(fase * Mathf.PI * 2f);
                if (cuadrada) onda = Mathf.Sign(onda) * 0.7f;
                float env = (1f - t) * Mathf.Clamp01(t * 25f);
                datos[i] = onda * env * amp;
            }
            var clip = AudioClip.Create(nombre, muestras, 1, sr, false);
            clip.SetData(datos, 0);
            return clip;
        }

        private static AudioClip CrearAcorde(string nombre, float duracion, float f1, float f2, float amp)
        {
            const int sr = 22050;
            int muestras = Mathf.Max(1, Mathf.RoundToInt(duracion * sr));
            float[] datos = new float[muestras];
            for (int i = 0; i < muestras; i++)
            {
                float t = i / (float)muestras;
                float s = i / (float)sr;
                float env = (1f - t) * Mathf.Clamp01(t * 20f);
                float onda = 0.5f * Mathf.Sin(s * f1 * Mathf.PI * 2f) + 0.5f * Mathf.Sin(s * f2 * Mathf.PI * 2f);
                datos[i] = onda * env * amp;
            }
            var clip = AudioClip.Create(nombre, muestras, 1, sr, false);
            clip.SetData(datos, 0);
            return clip;
        }

        private static AudioClip CrearRuido(string nombre, float duracion, float amp, bool sostenido)
        {
            const int sr = 22050;
            int muestras = Mathf.Max(1, Mathf.RoundToInt(duracion * sr));
            float[] datos = new float[muestras];
            var rng = new System.Random(nombre.GetHashCode());
            float previo = 0f;
            for (int i = 0; i < muestras; i++)
            {
                float t = i / (float)muestras;
                float blanco = (float)(rng.NextDouble() * 2.0 - 1.0);
                previo = Mathf.Lerp(previo, blanco, sostenido ? 0.25f : 0.65f);
                float env = sostenido ? Mathf.Sin(t * Mathf.PI) : (1f - t);
                datos[i] = previo * env * amp;
            }
            var clip = AudioClip.Create(nombre, muestras, 1, sr, false);
            clip.SetData(datos, 0);
            return clip;
        }
    }
}
