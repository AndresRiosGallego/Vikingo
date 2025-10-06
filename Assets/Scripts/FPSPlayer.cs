using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody))]
public class FPSPlayer : MonoBehaviour
{
    [Header("Movimiento")]
    public float moveSpeed = 5f;
    public float jumpForce = 5f;

    [Header("Camara")]
    public Transform playerCamera;
    public float sensitivity = 2f;
    public float maxLookX = 80f;
    public float minLookX = -80f;
    public Transform pointWeapon;

    [Header("Animator")]
    public Animator animator; // Referencia al Animator

    private Rigidbody rb;
    private Vikingo inputActions;
    private Vector2 moveInput;
    private Vector2 lookInput;
    private bool jumpPressed;

    private float rotX;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
        inputActions = new Vikingo();

        inputActions.Player.Move.performed += ctx => moveInput = ctx.ReadValue<Vector2>();
        inputActions.Player.Move.canceled += ctx => moveInput = Vector2.zero;

        inputActions.Player.Look.performed += ctx => lookInput = ctx.ReadValue<Vector2>();
        inputActions.Player.Look.canceled += ctx => lookInput = Vector2.zero;

        inputActions.Player.Jump.performed += ctx => jumpPressed = true;
    }

    void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
    }

    void OnEnable() => inputActions.Enable();
    void OnDisable() => inputActions.Disable();

    void FixedUpdate()
    {
        MovePlayer();
    }

    void Update()
    {
        LookAround();
        if(Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }
        else if(Mouse.current.leftButton.wasPressedThisFrame)
        {
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }
    }

    void MovePlayer()
    {
        Vector3 dir = transform.forward * moveInput.y + transform.right * moveInput.x;
        Vector3 targetVel = dir * moveSpeed;
        targetVel.y = rb.linearVelocity.y;
        rb.linearVelocity = targetVel;

        if (jumpPressed && IsGrounded())
        {
            rb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
        }
        jumpPressed = false;

        // 5. Animaciones
        animator.SetFloat("VelX", moveInput.x);
        animator.SetFloat("VelY", moveInput.y);
    }

    void LookAround()
    {
        float mouseX = lookInput.x * sensitivity;
        float mouseY = lookInput.y * sensitivity;

        // Rotar c�mara vertical
        rotX -= mouseY;
        rotX = Mathf.Clamp(rotX, minLookX, maxLookX);
        playerCamera.localRotation = Quaternion.Euler(rotX, 0, 0);

        // Rotar cuerpo horizontal
        transform.Rotate(Vector3.up * mouseX);
    }

    bool IsGrounded()
    {
        return Physics.Raycast(transform.position, Vector3.down, 1.1f);
    }

    public void EquipWeapon(GameObject weaponPrefab)
    {
        if (pointWeapon.childCount > 0)
        {
            foreach (Transform child in pointWeapon)
            {
                Destroy(child.gameObject);
            }
        }

        // Instancia una copia del arma (sin el script de rotación)
        GameObject weaponInstance = Instantiate(weaponPrefab, pointWeapon.position, pointWeapon.rotation, pointWeapon);

        // ✅ Si por alguna razón el prefab aún tiene el script CollectiblePickaxe, lo eliminamos
        var collectibleScript = weaponInstance.GetComponent<CollectibleWeapon>();
        if (collectibleScript != null)
            Destroy(collectibleScript);

        weaponInstance.transform.localPosition = Vector3.zero;
        weaponInstance.transform.localRotation = Quaternion.identity;
        
        //currentWeapon = weaponInstance.GetComponent<WeaponPickaxe>();
        //if (currentWeapon == null)
        //{
        //    Debug.LogError("El prefab del arma no tiene el script WeaponPickaxe.");
        //}
    }

}
