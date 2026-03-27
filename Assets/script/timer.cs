using UnityEngine;
using TMPro;

public class GameTimer : MonoBehaviour
{
    // toma de referencia el txt asignado en el gameplay 
    [SerializeField] TextMeshProUGUI timerText;

    float timeSurvived = 0f;
    bool isRunning = true;

    void Update()
    {
        if (!isRunning) return;

        // se suma el tiempo 
        timeSurvived += Time.deltaTime;

        // aqui se muestrta el texto en segundos 
        timerText.text = "Tiempo: " + Mathf.FloorToInt(timeSurvived).ToString();
    }

    // Método para detener el timer cuando el jugador pierda 
    public void StopTimer()
    {
        isRunning = false;
    }

    // metodo para que se reinicie el contador 
    public void ResetTimer()
    {
        timeSurvived = 0f;
        isRunning = true;
    }
}