using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    public GameObject[] enemyCars; //prefabs de los carros enemigos 

    public float spawnInterval = 2f; // tiempo entre aparicion 

    // posiciones X de los cariles 
    public float[] lanes = { -1.5f, 0f, 1.5f };

    void Start()
    {
        //aqui llama a spawenemyy cada cierto tiempoo para que se vaya generando 
        InvokeRepeating(nameof(SpawnEnemy), 1f, spawnInterval);
    }

    void SpawnEnemy()
    {
        //si no hay carros asignados no se hace nada 
        if (enemyCars.Length == 0) return;

        //escoge un carril alaeatorio y un carro al azar para aparecer
        int laneIndex = Random.Range(0, lanes.Length);
        int carIndex = Random.Range(0, enemyCars.Length);
        // y aqui se posiciona arriba de la camara  para que parezca mas realista a pesar de que es un juego 2d xd
        float spawnY = Camera.main.transform.position.y + 6f;

        Vector3 spawnPosition = new Vector3(lanes[laneIndex], spawnY, 0);
        // y crea el enemigo en esa posicion de los cariles o lineas 
        Instantiate(enemyCars[carIndex], spawnPosition, Quaternion.identity);
    }
}