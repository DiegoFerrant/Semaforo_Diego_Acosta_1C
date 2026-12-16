using UnityEngine;
using UnityEngine.SceneManagement;

public class VolverAlMenu : MonoBehaviour
{
    public void IrMenuPrincipal()
    {
        SceneManager.LoadScene("Menu");
        Debug.Log("He cambiado de escena");
    }
}
