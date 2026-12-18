 using UnityEngine;
using System.Collections;

public class Auto : MonoBehaviour
{
    //Variables
    public GameObject[] BloqueColores;
    public bool flag;
    private Coroutine miCorrutina;

    public IEnumerator CorrutinaRotarAutomatico()
    {
        Bloque1();
        //Espera
        yield return new WaitForSeconds(2.5f);
        Bloque2();
        //Espera
        yield return new WaitForSeconds(2.5f);
        Bloque3();
        //Espera
        yield return new WaitForSeconds(2.5f);
        flag = false;
        RotarAutomatico();
    }
    //IniciaCorrutina
    public void RotarAutomatico()
    {
        //Compruebo si esta bajada la bandera
        if (flag == false)
        {
            //Subo la bandera
            flag = true;
            miCorrutina = StartCoroutine(CorrutinaRotarAutomatico());
 
        }
    }

    public void DetenerCorrutinas()
    {
        // Detiene las corrutinas activas en la escena
        StopAllCoroutines();
    }

    public void DetenerUnaCorrutina()
    {
        //Detiene la corrutina especificada
        StopCoroutine(miCorrutina);
        //Volver a rojo
        flag = false;
        //Buena practica
        miCorrutina = null;
    }

    public void Bloque1()
    {
        //Cojo el array rojo y lo enciendo
        BloqueColores[0].SetActive(true);
        //cojo los array amarillo y verde y los apago
        BloqueColores[1].SetActive(false);
        BloqueColores[2].SetActive(false);
    }
    public void Bloque2()
    {
        BloqueColores[1].SetActive(true);
        BloqueColores[0].SetActive(false);
        BloqueColores[2].SetActive(false);
    }
    public void Bloque3()
    {
        BloqueColores[2].SetActive(true);
        BloqueColores[0].SetActive(false);
        BloqueColores[1].SetActive(false);
    }
}
