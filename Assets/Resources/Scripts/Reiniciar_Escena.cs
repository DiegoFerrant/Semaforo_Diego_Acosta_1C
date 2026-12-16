using UnityEngine;
using UnityEngine.SceneManagement;

public class Reiniciar_Escena : MonoBehaviour
{
    public void ReiniciarEscena()
    {
        //Lo mismo,es como volver al gameplay
        SceneManager.LoadScene("Gameplay");
    }
}
