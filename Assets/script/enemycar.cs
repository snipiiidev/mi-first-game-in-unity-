using UnityEngine;

public class EnemyCar : MonoBehaviour
{
    public float speed = 6f; //velocidad del carro 

    void Update()
    { //se mueve para abajo 
        transform.Translate(Vector2.down * speed * Time.deltaTime);
    }

    void OnBecameInvisible()
    { //se destruye el carro cuando se destruye 
        Destroy(gameObject);
    }
}