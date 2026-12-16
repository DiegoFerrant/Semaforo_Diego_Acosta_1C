using UnityEngine;
using System.Collections;

public class ModoAutomatico : MonoBehaviour
{
    public GameObject[] bloquesColores;
    public bool flag;
    private Coroutine miCorrutina;
    
    //Corrutina, normalmente private
    private IEnumerator CorrutinaRotarAutomatico()
    {
        CambiarRojo();
        yield return new WaitForSeconds(2.5f);
        CambiarAmarillo();
        yield return new WaitForSeconds(2.5f);
        CambiarVerde();
        yield return new WaitForSeconds(2.5f);
        RotarAutomatico();
    }
    
    //Funcion que llama a la Corrutina
    public void RotarAutomatico()
    {
        if (flag == false)
        {
            miCorrutina = StartCoroutine(CorrutinaRotarAutomatico());
        }
        flag = false;
    }
    public void DetenerCorrutinas()
    {
        StopAllCoroutines();
    }
    public void DetenerUnaCorrutina()
    {
        StopCoroutine(miCorrutina);
        miCorrutina = null;
    }

    public void CambiarRojo()
    {
        //Enciendo el indice 0 del array de bloques,que es el rojo
        bloquesColores[0].SetActive(true);
        //Apago los indices 1 y 2 del array de bloques ,que son el amarillo y el verde
        bloquesColores[1].SetActive(false);
        bloquesColores[2].SetActive(false);
    }

    public void CambiarAmarillo()
    {
        bloquesColores[0].SetActive(false);
        bloquesColores[1].SetActive(true);
        bloquesColores[2].SetActive(false);
    }

    public void CambiarVerde()
    {
        bloquesColores[0].SetActive(false);
        bloquesColores[1].SetActive(false);
        bloquesColores[2].SetActive(true);
    }
}
