using UnityEngine;
using UnityEngine.SceneManagement;

public class Reset : MonoBehaviour
{
    //Función para ir a la escena de gameplay
    public void Resett()
    {
        SceneManager.LoadScene("Gameplay");
    }
}
