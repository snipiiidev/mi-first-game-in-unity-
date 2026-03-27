using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TrafficSpawner : MonoBehaviour
{
    // Modelo del carro enemigo
    [SerializeField] List<GameObject> carModels = new List<GameObject>();

    // las posiciones de  los carriles 
    [SerializeField] List<GameObject> carPosRef = new List<GameObject>();

    // carros que estan en la pantalla
    List<GameObject> gencarModels = new List<GameObject>();

    // Velocidad de los carros enemigos
    [SerializeField] float carSpeed = 3f;

    // tiempo en el que aparecen 
    float firstTime = 1f;

    // y tiempo entre cada generaci�n de carros
    float nextTime = 1f;

    void Start()
    {
        // aqui se espera un poco y se generan los primeros carros <<<<<<<<<<
        Invoke("addCars", firstTime);
    }

    void Update()
    {
        // aqui se mueve todos los carros 
        moveCars();
    }

    void addCars()
    {
        // aqui se verifica que haya moidelos y posiciones donde el carro se ponga<<<<<
        if (carModels.Count == 0 || carPosRef.Count == 0)
        {
            Debug.LogError("Faltan modelos de carros o posiciones de spawn");
            return;
        }

        //cantidad de carros que apareceran 
        int carsToSpawn = Random.Range(1, carPosRef.Count + 1);

        // aqui se guaran los cariles ya usados 
        List<int> usedLanes = new List<int>();

        for (int i = 0; i < carsToSpawn; i++)
        {
            int posInd = Random.Range(0, carPosRef.Count);

            // Evita que dos carros aparezcan en el mismo carril
            if (usedLanes.Contains(posInd))
                continue;
            usedLanes.Add(posInd);
            int carInd = Random.Range(0, carModels.Count);
            //se crea el carro en el carril elegido 
            GameObject car = Instantiate(
                carModels[carInd],
                carPosRef[posInd].transform.position,
                Quaternion.identity,
                transform
            );

            gencarModels.Add(car);
        }

        // se usa un tiempo random para el siguiente spawn del carro enemigo<
        nextTime = Random.Range(1f, 2f);

        StartCoroutine(addCarAfter());
    }

    IEnumerator addCarAfter()
    { //espera y vuelve a generar carros 
        yield return new WaitForSeconds(nextTime);

        addCars();
    }

    void moveCars()
    {
       //recore la lista al reves para evitar errores al borrar los carros
        for (int i = gencarModels.Count - 1; i >= 0; i--)
        {
            GameObject car = gencarModels[i];

            // este es el movimiento en el carro va para atras y se borra 
            car.transform.Translate(Vector3.down * carSpeed * Time.deltaTime);

            // a la camara pasar al carro enemigo se borra de la scena 
            float destroyY = Camera.main.transform.position.y - 20f;

            //si el carro sale se borra 
            if (car.transform.position.y < destroyY)
            {
                Destroy(car);
                gencarModels.RemoveAt(i);
            }
        }
    }
}