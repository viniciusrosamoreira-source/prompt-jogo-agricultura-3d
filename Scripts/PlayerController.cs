using UnityEngine;

/// <summary>
/// Controlador de movimento do jogador em terceira pessoa.
/// Suporta caminhar, correr, pular, nadar e montar.
/// </summary>
[RequireComponent(typeof(CharacterController))]
public class PlayerController : MonoBehaviour
{
    [Header("Movimento")]
    public float walkSpeed = 4f;
    public float runSpeed = 7f;
    public float jumpForce = 6f;
    public float gravity = -15f;
    public float staminaMax = 100f;
    public float staminaDrain = 20f;
    public float staminaRegen = 15f;

    [Header("Referências")]
    public Transform cameraTransform;
    public Animator animator;

    private CharacterController controller;
    private Vector3 velocity;
    private float currentStamina;
    private bool isGrounded;
    private bool isRunning;
    private bool isMounted;

    void Start()
    {
        controller = GetComponent<CharacterController>();
        currentStamina = staminaMax;

        if (cameraTransform == null && Camera.main != null)
            cameraTransform = Camera.main.transform;
    }

    void Update()
    {
        HandleMovement();
        HandleStamina();
        UpdateAnimator();
    }

    void HandleMovement()
    {
        isGrounded = controller.isGrounded;

        if (isGrounded && velocity.y < 0)
            velocity.y = -2f;

        float horizontal = Input.GetAxis("Horizontal");
        float vertical = Input.GetAxis("Vertical");

        Vector3 direction = new Vector3(horizontal, 0f, vertical).normalized;

        if (direction.magnitude >= 0.1f)
        {
            // Rotaciona o personagem na direção do movimento relativo à câmera
            float targetAngle = Mathf.Atan2(direction.x, direction.z) * Mathf.Rad2Deg + cameraTransform.eulerAngles.y;
            transform.rotation = Quaternion.Euler(0f, targetAngle, 0f);

            Vector3 moveDir = Quaternion.Euler(0f, targetAngle, 0f) * Vector3.forward;

            isRunning = Input.GetKey(KeyCode.LeftShift) && currentStamina > 0;
            float speed = isRunning ? runSpeed : walkSpeed;

            controller.Move(moveDir.normalized * speed * Time.deltaTime);
        }
        else
        {
            isRunning = false;
        }

        // Pulo
        if (Input.GetButtonDown("Jump") && isGrounded && !isMounted)
        {
            velocity.y = Mathf.Sqrt(jumpForce * -2f * gravity);
        }

        // Gravidade
        velocity.y += gravity * Time.deltaTime;
        controller.Move(velocity * Time.deltaTime);
    }

    void HandleStamina()
    {
        if (isRunning)
        {
            currentStamina -= staminaDrain * Time.deltaTime;
            if (currentStamina <= 0)
            {
                currentStamina = 0;
                isRunning = false;
            }
        }
        else
        {
            currentStamina += staminaRegen * Time.deltaTime;
            if (currentStamina > staminaMax)
                currentStamina = staminaMax;
        }
    }

    void UpdateAnimator()
    {
        if (animator == null) return;

        float speed = controller.velocity.magnitude;
        animator.SetFloat("Speed", speed);
        animator.SetBool("IsGrounded", isGrounded);
        animator.SetBool("IsRunning", isRunning);
    }

    public float GetStaminaNormalized() => currentStamina / staminaMax;

    public void Mount(Transform mount)
    {
        isMounted = true;
        // Lógica de montar (anexar ao animal/trator)
        transform.SetParent(mount);
        transform.localPosition = Vector3.up * 1.5f;
    }

    public void Dismount()
    {
        isMounted = false;
        transform.SetParent(null);
    }
}