using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;
using System.Collections.Generic;

public class MENU : MonoBehaviour
{
    public TMP_InputField NOMBREINPUT; //campo donde el jugador escribe su nombre
    public TextMeshProUGUI TOP3TEXT; // el texto de la scena donde se mostrara el top 3 

    private DatabaseManager db; 

    public static string nombreJugador; // aqui se guarda el nombre para usarlo en otras scenas<

    void Start()
    {
        //busca el database 
        db = FindObjectOfType<DatabaseManager>();

        if (db == null)
        {
            Debug.LogError("No se encontró DatabaseManager");
            return;
        }

        MostrarTop(); // se muesta el top de los mejores tiempos en la partida
    }

    public void Jugar()
    { //si el jugador no escribio nada no hace nada
        if (string.IsNullOrEmpty(NOMBREINPUT.text)) return;

        nombreJugador = NOMBREINPUT.text; //guarda el nombre y abajo se encarga de cargar el gampkay

        SceneManager.LoadScene("gamePlay");
    }

    void MostrarTop()
    { // se obtiene el top 3 de las base de datos osea el mejor tiempo
        List<Score> top = db.GetTop3();

        TOP3TEXT.text = "TOP 3:\n\n";

        int pos = 1;

        foreach (var s in top)
        {
            //aqui se convierte ek tiempo a minutos con segundos 
            int minutos = Mathf.FloorToInt(s.tiempo / 60);
            int segundos = Mathf.FloorToInt(s.tiempo % 60);


             // agrega cada jugador al texto 
            TOP3TEXT.text += pos + ". " + s.nombre + "  " +
                minutos.ToString("00") + ":" +
                segundos.ToString("00") + "\n\n";

            pos++;
        }
    }
}