using UnityEngine;

namespace FugaDelMisti
{
    public sealed class PerfilMovimiento : ScriptableObject
    {
        public AnimationClip reposo, carrera, salto, caida, impulso, aterrizaje;
        [Min(.01f)] public float mezcla = .09f;
        [Min(.01f)] public float duracionAterrizaje = .16f;
        public void Aplicar(Animation anim)
        {
            Agregar(anim, "Reposo", reposo, true);
            Agregar(anim, "Carrera", carrera, true);
            Agregar(anim, "Salto", salto, false);
            Agregar(anim, "Caida", caida, false);
            Agregar(anim, "Impulso", impulso, false);
            Agregar(anim, "Aterrizaje", aterrizaje, false);
        }
        static void Agregar(Animation anim, string nombre, AnimationClip clip, bool repetir)
        {
            if (!clip || !clip.legacy) return;
            anim.AddClip(clip, nombre);
            anim[nombre].wrapMode = repetir ? WrapMode.Loop : WrapMode.ClampForever;
        }
    }
}
