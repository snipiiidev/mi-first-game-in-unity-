using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class playerCarController : MonoBehaviour
{
    // Velocidad del carro
    [SerializeField] float carSpeed = 5f;

    Rigidbody2D rd;

    float turnInput;
    float moveInput;

    void Start()
    {
        // Obtenemos el Rigidbody del carro
        rd = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        // Reiniciamos los valores cada frame eso es para que no haya movimientos infinitos 
        turnInput = 0;
        moveInput = 0;

        // Movimiento izquierda
        if (Keyboard.current.leftArrowKey.isPressed)
            turnInput = -1;

        // Movimiento derecha
        if (Keyboard.current.rightArrowKey.isPressed)
            turnInput = 1;

        // Movimiento hacia adelante
        if (Keyboard.current.upArrowKey.isPressed)
            moveInput = 1;

        // Movimiento hacia atrás
        if (Keyboard.current.downArrowKey.isPressed)
            moveInput = -1;
    }

    void FixedUpdate()
    {
        // Movimiento del carro
        Vector2 move = new Vector2(turnInput, moveInput);
        rd.MovePosition(rd.position + move * carSpeed * Time.fixedDeltaTime);
    }


    // Detecta colisión con carros enemigos
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("enemycar"))
        {
            Debug.Log("Choque con algun enemigo");

            FindObjectOfType<GameManager>().GameOver(); //unity llama la escena gameoverr

        }
    }
}