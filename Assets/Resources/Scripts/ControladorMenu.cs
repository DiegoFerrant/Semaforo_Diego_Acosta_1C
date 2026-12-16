using UnityEngine;

public class ControladorMenu : MonoBehaviour
{
    //Bloque de variables
    public GameObject panel;
    public bool estaEncendido;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        //Apagar Panel
        panel.SetActive(false);
    }
    //Funcion para encender apagar el panel automaticamente
    public void ControlPanel()
    {
        //Condicion == es comparación
        if(estaEncendido == false)
        {
            //Accion, = significa asignacion
            estaEncendido = true;
            //enciendo el panel
            panel.SetActive(true);
            //Lanzo un mensaje
            Debug.Log("He abierto el panel");
        }

        else
        {
            //Accion, = significa asignacion
            estaEncendido = false;
            //Apago el panel
            panel.SetActive(false);
            //Lanzo un mensaje
            Debug.Log("He cerrado el panel");
        }
    }
}
