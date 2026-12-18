using UnityEngine;

public class AbrirBotonAuto : MonoBehaviour
{
    //Bloque de variables
    public bool estaAbierto = false;
    // = significa asiganción
    public GameObject mostrarBoton ;

    public void FuncionAbrirBotonAuto()
    {
        // == significa comprobación
        if (estaAbierto == true)
        {
            //Aquí solo entra si se cumple la condición del if

            //Cambio el valor de bool
            estaAbierto = false;
            //Desactivo el GameObject del panel que he pasado por referencia arrastrando en Unity
            mostrarBoton.SetActive(false);
            //Lanzo un mensaje en la consola
            Debug.Log("El boton está cerrado");

        }
        else //Si la condición del if no se cumple entra aquí
        {
            //Cambio el valor de bool
            estaAbierto = true;
            //Desactivo el GameObject del panel que he pasado por referencia arrastrando en Unity
            mostrarBoton.SetActive(true);
            //Lanzo un mensaje en la consola
            Debug.Log("El boton está abierto");
        }
    }
}

