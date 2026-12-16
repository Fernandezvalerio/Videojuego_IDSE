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

        private static readonly int[] MetasDeTiempo =
        {
            45, 50, 45, 55, 55, 60, 65, 65, 70, 85, 100, 110
        };

        public static int MetaDeTiempo(int nivel) => MetasDeTiempo[Mathf.Clamp(nivel - 1, 0, MetasDeTiempo.Length - 1)];

        public static int PenalizacionDeTiempo(int nivel, float segundos) =>
            Mathf.FloorToInt(Mathf.Clamp(segundos - MetaDeTiempo(nivel), 0f, 100f));

        public static int PuntuacionConTiempo(int nivel, int puntos, float segundos) =>
            Mathf.Clamp(puntos - PenalizacionDeTiempo(nivel, segundos), 0, 100);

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

        private const string ClaveUltimoNivel = "FugaDelMisti.UltimoNivelJugado";

        internal static void RegistrarNivelJugado(int nivel)
        {
            if (!Desbloqueado(nivel) || PlayerPrefs.GetInt(ClaveUltimoNivel, 0) == nivel) return;
            PlayerPrefs.SetInt(ClaveUltimoNivel, nivel);
            PlayerPrefs.Save();
        }

        internal static int NivelParaContinuar
        {
            get
            {
                int ultimo = PlayerPrefs.GetInt(ClaveUltimoNivel, 0);
                return Desbloqueado(ultimo) ? ultimo : NivelDisponible;
            }
        }

        internal static bool PuedeContinuar =>
            Desbloqueado(PlayerPrefs.GetInt(ClaveUltimoNivel, 0)) || NivelDisponible > 1 || Completado(1);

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
