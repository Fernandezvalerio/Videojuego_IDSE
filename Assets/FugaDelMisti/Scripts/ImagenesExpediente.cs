using UnityEngine;

namespace FugaDelMisti
{
    internal sealed class ImagenesExpediente : ScriptableObject
    {
        [SerializeField] private Texture2D[] escenarios;
        [SerializeField] private Texture2D pruebas;
        [SerializeField] private Texture2D marco;
        [SerializeField] private AudioClip clic;

        internal Texture2D Pruebas => pruebas;
        internal Texture2D Marco => marco;
        internal AudioClip Clic => clic;

        internal Texture2D Escenario(int nivel) =>
            escenarios != null && nivel >= 1 && nivel <= escenarios.Length ? escenarios[nivel - 1] : null;
    }
}
