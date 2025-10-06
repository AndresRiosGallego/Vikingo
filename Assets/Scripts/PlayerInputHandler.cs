using UnityEngine;
using UnityEngine.InputSystem; // Necesario para InputAction.CallbackContext

public class PlayerInputHandler : MonoBehaviour
{
    [Header("Movement")]
    public float moveSpeed = 5f;
    public float jumpForce = 5f;
    public float gravity = -9.81f;

    [Header("Look")]
    public float lookSensitivity = 2f;
    public Transform playerCamera;

    [Header("Animator")]
    public Animator animator;

    private CharacterController controller;

    // Variables de Input y Velocidad
    private Vector2 moveInput;
    private Vector2 lookInput;
    private Vector3 velocity; // Almacena la velocidad vertical (gravedad y salto)
    private bool jumpInput;   // Bandera para el salto

    // -----------------------------------------------------
    // Métodos Base de Unity
    // -----------------------------------------------------

    private void Awake()
    {
        controller = GetComponent<CharacterController>();

        // Si la cámara no está asignada en el Inspector, buscarla
        if (playerCamera == null)
        {
            playerCamera = GetComponentInChildren<Camera>()?.transform;
        }
    }

    private void Update()
    {
        // 1. Manejar Rotación (Se hace en Update para que sea fluida)
        // Rotación horizontal del jugador (cuerpo)
        transform.Rotate(Vector3.up * lookInput.x * lookSensitivity * Time.deltaTime);
        // Rotación vertical de la cámara
        if (playerCamera != null)
        {
            playerCamera.Rotate(Vector3.left * lookInput.y * lookSensitivity * Time.deltaTime);
        }

        // 2. Lógica de Salto (Prioridad #1)
        // Ejecuta el salto en el MISMO frame en que se detecta el input.
        if (jumpInput && controller.isGrounded)
        {
            velocity.y = Mathf.Sqrt(jumpForce * -2f * gravity);
            jumpInput = false; // Reinicia la bandera inmediatamente después de saltar
        }

        // 3. Gravedad y Aterrizaje
        if (controller.isGrounded && velocity.y < 0)
        {
            // Resetea la velocidad vertical para "pegar" al jugador al suelo.
            // Asegúrate de que este valor sea menor que 0 para que isGrounded siga siendo true.
            velocity.y = -2f;
        }

        // Aplica la gravedad continua (siempre se aplica, incluso al saltar)
        velocity.y += gravity * Time.deltaTime;

        // 4. Movimiento
        // Movimiento en el plano XZ (horizontal)
        Vector3 moveVector = transform.right * moveInput.x + transform.forward * moveInput.y;

        // Aplica el movimiento horizontal y vertical
        controller.Move((moveVector * moveSpeed + velocity) * Time.deltaTime);

        // 5. Animaciones
        //animator.SetFloat("VelX", moveInput.x);
        //animator.SetFloat("VelY", moveInput.y);

    }

    // -----------------------------------------------------
    // Métodos de Callback del New Input System
    // -----------------------------------------------------

    public void OnMove(InputAction.CallbackContext context)
    {
        moveInput = context.ReadValue<Vector2>();
    }

    public void OnLook(InputAction.CallbackContext context)
    {
        lookInput = context.ReadValue<Vector2>();
    }

    public void OnJump(InputAction.CallbackContext context)
    {
        // Si la tecla ha sido pulsada (el pulso inicial), establece la bandera a true.
        if (context.performed)
        {
            jumpInput = true;
        }

        // Si la tecla ha sido liberada, establece la bandera a false.
        // Esto asegura que la bandera no se quede en true.
        if (context.canceled)
        {
            jumpInput = false;
        }
    }
}