using UnityEngine;
using SQLite;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using TMPro;

public class Score //puntaje 
{
    [PrimaryKey, AutoIncrement]
    public int id { get; set; }
    public string nombre { get; set; } //nombre del jugador
    public float tiempo { get; set; } //tiempo
}

public class DatabaseManager : MonoBehaviour
{
    private SQLiteConnection db; //aqui hace la conexion a la base de datos

    [Header("UI")]
    public TextMeshProUGUI textoTop3; //texto del top 3
    public TextMeshProUGUI textoMejor; //texto del mejor tiempo 

    void Awake()
    { //aqui crea la base de datos en el almacenamiento del juego 
        string path = Path.Combine(Application.persistentDataPath, "scores.db");
        db = new SQLiteConnection(path);

        db.CreateTable<Score>(); //crea la tabla si en dicho caso no existe <
        Debug.Log("Ruta DB: " + Application.persistentDataPath);

        // y se limpia los datos invalidos si hay 
        BorrarDatosBasura();

        DontDestroyOnLoad(gameObject); 
    }

    // elimina registros de base de datos con tiempos invalidos +99999
    public void BorrarDatosBasura()
    {
        db.Table<Score>()
          .Where(x => x.tiempo == 9999f)
          .Delete();
    }

    // se guardan el puntaje de los jugadores nuevos 
    public void SaveScore(string nombre, float tiempo)
    {
        if (string.IsNullOrEmpty(nombre))
            nombre = "Jugador";

        // esto evita tiempos no posibles 
        if (tiempo >= 9999f)
            return;

        Score s = new Score
        {
            nombre = nombre,
            tiempo = tiempo
        };

        db.Insert(s);
    }

    // esto devuelve los 3 mejores tiempos 
    public List<Score> GetTop3()
    {
        return db.Table<Score>()
                 .OrderByDescending(x => x.tiempo)
                 .Take(3)
                 .ToList();
    }

    // devuelve el mejor tiempo 
    public Score GetBestTime()
    {
        return db.Table<Score>()
                 .OrderBy(x => x.tiempo)
                 .FirstOrDefault();
    }

    // aqui se muiestra los datos en pantalla u se asigna donde va
    public void MostrarDatos()
    {
        // evita errores si no se asiogna los textos en el inspectos
        if (textoTop3 == null || textoMejor == null)
        {
            Debug.LogWarning("Faltan asignar los TextMeshPro en el inspector");
            return;
        }

        // TOP 3
        var top3 = GetTop3();

        textoTop3.text = "TOP 3\n";

        for (int i = 0; i < top3.Count; i++)
        {
            textoTop3.text += $"{i + 1}. {top3[i].nombre} - {top3[i].tiempo:F2}s\n";
        }

        // MEJOR TIEMPO
        var best = GetBestTime();

        if (best != null)
        {
            textoMejor.text = $"Mejor:\n{best.nombre} - {best.tiempo:F2}s";
        }
        else
        {
            textoMejor.text = "Sin datos";
        }
    }
}