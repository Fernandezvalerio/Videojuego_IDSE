using UnityEngine;
using UnityEngine.SceneManagement;

namespace FugaDelMisti
{
    public static class RutaCampana
    {
        public const string CarpetaNiveles = "Assets/FugaDelMisti/Scenes/Campana";
        public const string Menu = "MenuPrincipal";
        public const string Creditos = "Creditos";

        private static readonly (string escena, string titulo)[] Niveles =
        {
            ("AzoteasCentroI_Arte", "Azoteas del Centro I"),
            ("AzoteasCentroII", "Azoteas del Centro II"),
            ("TunelesAguaI", "Túneles del Sistema de Agua I"),
            ("AzoteasCentroIII", "Azoteas del Centro III"),
            ("TunelesAguaII", "Túneles del Sistema de Agua II"),
            ("FugaFinalChili", "Del Centro al Chili"),
            ("Nivel7", "Zona Industrial I"),
            ("Nivel8", "Zona Industrial II"),
            ("Nivel9", "Borde del Misti I"),
            ("BordeMistiII", "Borde del Misti II"),
            ("LaHuidaI", "La Huida I"),
            ("LaHuidaII", "La Huida II"),
        };

        public static string ClaveCompletado(int nivel) =>
            nivel == 1 ? "FugaDelMisti.AzoteasI.Completed" : $"FugaDelMisti.Nivel{nivel}.Completed";

        public static bool Completado(int nivel) => PlayerPrefs.GetInt(ClaveCompletado(nivel), 0) == 1;

        public static bool Desbloqueado(int nivel)
        {
            if (nivel < 1 || nivel > TotalNiveles) return false;
            for (int anterior = 1; anterior < nivel; anterior++)
                if (!Completado(anterior)) return false;
            return true;
        }

        public static int NivelDisponible
        {
            get
            {
                for (int nivel = 1; nivel < TotalNiveles; nivel++)
                    if (!Completado(nivel)) return nivel;
                return TotalNiveles;
            }
        }

        public static int TotalNiveles => Niveles.Length;

        public static string Escena(int nivel) =>
            nivel >= 1 && nivel <= TotalNiveles ? Niveles[nivel - 1].escena : string.Empty;

        public static string Titulo(int nivel) => Niveles[nivel - 1].titulo;

        public static bool Cargar(string escena)
        {
            if (string.IsNullOrEmpty(escena) || !Application.CanStreamedLevelBeLoaded(escena))
                return false;

            for (int nivel = 1; nivel <= TotalNiveles; nivel++)
                if (Escena(nivel) == escena && !Desbloqueado(nivel)) return false;

            SceneManager.LoadScene(escena);
            return true;
        }
    }
}
