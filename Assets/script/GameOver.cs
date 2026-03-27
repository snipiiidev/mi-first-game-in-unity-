using UnityEngine;
using UnityEngine.SceneManagement;

public class GameOver : MonoBehaviour
{
    public void PlayAgain()
    {//Aqui carga de nuevo la scena si se le da al boton blanco 
        SceneManager.LoadScene("gamePlay");
    }
}