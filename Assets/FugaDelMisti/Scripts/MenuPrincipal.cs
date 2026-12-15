using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuPrincipal : MonoBehaviour
{
    [SerializeField] private string escenaJuego = "AzoteasCentroI_Arte";
    [SerializeField] private string escenaCreditos = "Creditos";

    public void Jugar()
    {
        Cargar(escenaJuego);
    }

    public void Creditos()
    {
        Cargar(escenaCreditos);
    }

    public void Salir()
    {
        Debug.Log("Salir del juego");
        Application.Quit();
    }

    private void Cargar(string escena)
    {
        if (Application.CanStreamedLevelBeLoaded(escena))
            SceneManager.LoadScene(escena);
        else
            Debug.LogWarning("La escena '" + escena + "' no está en Build Settings.");
    }
}