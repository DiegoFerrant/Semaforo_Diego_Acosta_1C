using UnityEngine;
using UnityEngine.SceneManagement;

public class Cambiar_Escena : MonoBehaviour
{
    //Funcion para ir a la escena de gameplay
    public void IrGameplay() 
    {
        //Llamada para cambiar escene a la escena "Gameplay"
        SceneManager.LoadScene("Gameplay");
        //Mensaje por consola
        Debug.Log("He cambiado de escena");
    }
}
