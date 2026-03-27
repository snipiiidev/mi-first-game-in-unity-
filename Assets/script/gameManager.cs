using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    private DatabaseManager db;

    float tiempo = 0f; //tiempo que dura la partida
    bool terminado = false; //esto es para saber si el juego termino

    void Start()
    {
        // esto es para que busque automaticamente el databaseManager
        db = FindFirstObjectByType<DatabaseManager>();

       //en dicho casi que no se encuentre muestra error 
        if (db == null)
        {
            Debug.LogError("No se encontró DatabaseManager");
        }
    }

    void Update()
    {
        if (!terminado) //mientras el juego aun no termine se sigue contando el tiempo 
        {
            tiempo += Time.deltaTime;
        }
    }
    public void GameOver()
    {
        if (terminado) return; // evita que esta funcion se ejecuta mas de una sola vez
        terminado = true;

        if (db != null)
        {                      //aqui se gyarda el puntaje en la base de datos 
            db.SaveScore(MENU.nombreJugador, tiempo);
        }
        else
        {
            Debug.LogError("DB es null, no se pudo guardar");
        }
        // y si el jugador es malo y pierde sale la scena de gameover
        SceneManager.LoadScene("gameOver");
    }
}