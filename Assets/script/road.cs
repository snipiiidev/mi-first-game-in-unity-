using System.Collections.Generic;
using UnityEngine;

public class roadgenerater : MonoBehaviour
{
    // Prefab del modelo de carretera que se va a repetir ojito esta eliminado 
    [SerializeField] GameObject roadModel;

   //esta es la altura de cada segmento donde se va a colocar una arriba de otro 
    [SerializeField] float roadModelHight = 5;

    // Velocidad a la que se moverá la carretera hacia abajo
    [SerializeField] float roadMoveSpeed = 7;
    //segmento activo 
    List<GameObject> models = new List<GameObject>();
    void Start()
    {
   //Genera varios segmentos al inicio para llenar la pantalla
      for (int i = 0; i < 6; i++)
        {
           Vector2 newPos = generatroadmodel();
            GameObject modelObj = Instantiate(
          roadModel,newPos,Quaternion.identity, transform);
            // Guardamos el segmento en la lista
            models.Add(modelObj);
        }
    }
  // Método que calcula la posición donde aparecerá el siguiente segmento
Vector2 generatroadmodel()
    {
        // esa e la Posición base en Y
        float yAxis = transform.position.y;

        // Si ya existen modelos, colocamos el siguiente encima del último
        if (models.Count > 0)
        {
            yAxis = models[models.Count - 1].transform.position.y + roadModelHight;
        }

        // esa e la Nueva posición del segmento
        Vector2 newPos = new Vector2(transform.position.x, yAxis);

        // Creamos el nuevo segmento
        GameObject modelobj = Instantiate(roadModel, newPos, Quaternion.identity, transform);

        // guardamos el segmento en la lista
        models.Add(modelobj);

        return newPos;
    }

    
    void Update()
    {
        // Llamamos al método que mueve la carretera
        moveRoad();
    }

    // Método encargado de mover los segmentos de carretera
    void moveRoad()
    {
        for (int i = 0; i < models.Count; i++)
        {
            GameObject model = models[i];
            // se mueve el segmento para abajo haciendo un efecto que va para abajo 
            model.transform.Translate(new Vector2(0, -1) * roadMoveSpeed * Time.deltaTime);

            // Si el segmento ya salió de la pantalla lo eliminamos pa lo carrooo  
            if (model.transform.position.y < transform.position.y)
            {
                models.Remove(model);
                Destroy(model);

                // Generamos un nuevo segmento al final de la carretera
                generatroadmodel();
            }
        }
    }
}