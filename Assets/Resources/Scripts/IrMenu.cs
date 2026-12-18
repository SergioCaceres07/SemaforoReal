using UnityEngine;
using UnityEngine.SceneManagement;

public class IrMenu : MonoBehaviour
{
    //Función para ir a la escena de gameplay
    public void IrMenuu()
    {
        SceneManager.LoadScene("Menu");
    }
}
