using UnityEngine;
using Photon.Pun;

public class Player : MonoBehaviourPunCallbacks
{
    [Header("Configuración de Movimiento")]
    public float moveSpeed = 8f;
    public float jumpForce = 5f;
    
    [Header("Referencias")]
    public Rigidbody rb;
    public LayerMask groundLayer; // Capa para detectar el suelo
    public Transform groundCheck; // Un objeto vacío bajo los pies del player
    
    private bool isGrounded;
    private float groundCheckRadius = 0.2f;

    void Awake()
    {
        // Si no soy el dueño, el Rigidbody no debe ser afectado por mis físicas locales
        // para evitar que el personaje "tiemble" al ser movido por la red.
        if (!photonView.IsMine)
        {
            rb.isKinematic = true; 
        }
    }

    void Update()
    {
        if (!photonView.IsMine) return;

        // Detección de suelo
        isGrounded = Physics.CheckSphere(groundCheck.position, groundCheckRadius, groundLayer);

        // Salto (se pone en Update para no perder el click)
        if (Input.GetButtonDown("Jump") && isGrounded)
        {
            Saltar();
        }
    }

    void FixedUpdate()
    {
        if (!photonView.IsMine) return;

        Mover();
    }

    void Mover()
    {
        float x = Input.GetAxisRaw("Horizontal");
        float z = Input.GetAxisRaw("Vertical");

        // Calculamos la dirección relativa a hacia donde mira el personaje
        Vector3 moveDir = (transform.right * x + transform.forward * z).normalized;
        
        // Aplicamos velocidad manteniendo la velocidad vertical actual del Rigidbody
        rb.velocity = new Vector3(moveDir.x * moveSpeed, rb.velocity.y, moveDir.z * moveSpeed);
    }

    void Saltar()
    {
        // Reseteamos la velocidad en Y para que el salto siempre tenga la misma fuerza
        rb.velocity = new Vector3(rb.velocity.x, 0, rb.velocity.z);
        rb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
    }
}