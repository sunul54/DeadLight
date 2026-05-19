using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class PlayerController : MonoBehaviour
{
    [Header("Movement Settings")]
    public float walkSpeed = 5f;
    public float runSpeed = 9f;
    public float crouchSpeed = 3f;
    public float gravity = -9.81f;
    public float jumpHeight = 1.5f;

    [Header("Mouse Look Settings")]
    public float mouseSensitivity = 200f;

    [Header("Ground Check Settings")]
    public Transform groundCheck;
    public float groundDistance = 0.2f;
    public LayerMask groundMask;

    [Header("Inventory System")]
    public InventorySystem inventorySystem;

    [Header("Stamina System")]
    public StaminaSystem staminaSystem;

    private CharacterController controller;
    private Transform camTransform;
    private Vector3 velocity;
    private float xRotation = 0f;

    private bool isGrounded;
    private bool isRunning;
    private bool isCrouching;
    private float originalHeight;
    private bool isInvOpen = false;

    void Start()
    {
        controller = GetComponent<CharacterController>();
        camTransform = Camera.main != null ? Camera.main.transform : null;

        originalHeight = controller.height;

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    void Update()
    {
        HandleInventoryToggle();
        HandleMouseLook();
        CheckGround();
        HandleMovement();
        HandleCrouch();
        HandleRun();
    }

    // ---------------- 인벤토리 ----------------
    private void HandleInventoryToggle()
    {
        if (Input.GetKeyDown(KeyCode.Tab))
        {
            if (!isInvOpen) OpenInventory();
            else CloseInventory();
        }

        if (Input.GetKeyDown(KeyCode.Escape) && isInvOpen)
        {
            CloseInventory();
        }
    }

    private void OpenInventory()
    {
        isInvOpen = true;
        if (inventorySystem != null) inventorySystem.SetOpen(true);

        Cursor.visible = true;
        Cursor.lockState = CursorLockMode.None;
    }

    private void CloseInventory()
    {
        isInvOpen = false;
        if (inventorySystem != null) inventorySystem.SetOpen(false);

        Cursor.visible = false;
        Cursor.lockState = CursorLockMode.Locked;
    }

    // ---------------- 마우스 ----------------
    private void HandleMouseLook()
    {
        if (isInvOpen || camTransform == null) return;

        float mouseX = Input.GetAxis("Mouse X") * mouseSensitivity * Time.deltaTime;
        float mouseY = Input.GetAxis("Mouse Y") * mouseSensitivity * Time.deltaTime;

        xRotation -= mouseY;
        xRotation = Mathf.Clamp(xRotation, -80f, 80f);
        camTransform.localRotation = Quaternion.Euler(xRotation, 0f, 0f);

        transform.Rotate(Vector3.up * mouseX);
    }

    // ---------------- 지면 체크 ----------------
    private void CheckGround()
    {
        isGrounded = Physics.CheckSphere(groundCheck.position, groundDistance, groundMask);

        if (isGrounded && velocity.y < 0f)
            velocity.y = -2f;
    }

    // ---------------- 이동 ----------------
    private void HandleMovement()
    {
        float x = Input.GetAxis("Horizontal");
        float z = Input.GetAxis("Vertical");

        Vector3 move = transform.right * x + transform.forward * z;

        float speed = walkSpeed;

        // ⭐ 달리기 + 스테미나 조건
        if (isRunning && staminaSystem != null && staminaSystem.CanRun())
        {
            speed = runSpeed;
            staminaSystem.DrainStamina();
        }
        else if (isCrouching)
        {
            speed = crouchSpeed;
        }

        controller.Move(move * speed * Time.deltaTime);

        // ⭐ 점프 (스페이스바)
        if (Input.GetKeyDown(KeyCode.Space) && isGrounded && !isCrouching)
        {
            velocity.y = Mathf.Sqrt(jumpHeight * -2f * gravity);
        }

        velocity.y += gravity * Time.deltaTime;
        controller.Move(velocity * Time.deltaTime);
    }


    // ---------------- 달리기 ----------------
    private void HandleRun()
    {
        isRunning = Input.GetKey(KeyCode.LeftShift) && !isCrouching;
    }

    // ---------------- 웅크리기 ----------------
    private void HandleCrouch()
    {
        if (Input.GetKey(KeyCode.LeftControl))
        {
            if (!isCrouching)
            {
                isCrouching = true;
                controller.height = originalHeight * 0.5f;
            }
        }
        else if (isCrouching)
        {
            isCrouching = false;
            controller.height = originalHeight;
        }
    }
}
