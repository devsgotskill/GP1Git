using UnityEngine.UI;
using UnityEngine;
using UnityEngine.EventSystems;

[RequireComponent(typeof(CharacterController))]
public class PlayerMovement : MonoBehaviour
{
    [Header("Movement Settings")]
    [SerializeField] private float walkSpeed = 2f;
    [SerializeField] private float sprintSpeed = 5f;
    [SerializeField] private float crouchSpeed = 1.4f;
    [SerializeField] private float gravity = -15f;
    [SerializeField] private float jumpHeight = 1.4f;

    [Header("Crouching Settings")]
    [SerializeField] private float crouchHeight = 1f;
    [SerializeField] private Transform cameraTransform;
    [SerializeField] private float crouchCameraOffset = 1.5f;
    [SerializeField] private float crouchSmoothness = 15f;

    [Header("Advanced Jump Juice")]
    [SerializeField] private float coyoteTime = 0.2f;
    [SerializeField] private float jumpBufferTime = 0.15f;

    [Header("Movement Acceleration")]
    [SerializeField] private float acceleration = 9f;
    [SerializeField] private float deceleration = 14f;

    [Header("Knockback Settings")]
    [SerializeField] private float knockbackForce = 8f;
    [SerializeField] private float knockbackResistance = 5f;

    [Header("Camera References")]
    [SerializeField] private Look look;
    [Header("Footstep Audio")]
    [SerializeField] private AudioSource footstepAudioSource;
    [SerializeField] private AudioClip[] footstepSounds;

    [SerializeField] private float walkStepInterval = 0.55f;
    [SerializeField] private float sprintStepInterval = 0.3f;
    [SerializeField] private float crouchStepInterval = 0.75f;
    [SerializeField] private bool isSprinting;

    [Header("Stamina Settings")]
    [SerializeField] private float maxStamina = 100f;
    [SerializeField] private float staminaDrainRate = 20f;
    [SerializeField] private float walkingRegenRate = 8f;
    [SerializeField] private float idleRegenRate = 18f;
    [SerializeField] private float minimumSprintStamina = 20f;
    [SerializeField] private float staminaRecoveryThreshold = 10f;

    [Header("Stamina UI")]
    [SerializeField] private Slider staminaSlider;
    [SerializeField] private CanvasGroup staminaCanvasGroup;
    [SerializeField, Range(0f, 1f)] private float visibleStaminaAlpha = 0.8f;
    [SerializeField] private float staminaFadeSpeed = 4f;
    private float currentStamina;
    private bool sprintLocked;
    public float CurrentStamina => currentStamina;
    public float MaxStamina => maxStamina;

    private float footstepTimer;

    public bool IsCrouching => isCrouching;

    private Vector3 currentMoveVelocity;
    private Vector3 knockbackVelocity;

    private CharacterController controller;
    private PlayerInputActions inputActions;

    private Vector3 velocity;
    private Vector3 standingCenter;
    private Vector3 cameraDefaultPosition;

    private float standingHeight;
    private float coyoteTimeCounter;
    private float jumpBufferCounter;

    private bool isGrounded;
    private bool isCrouching;

    private void HandleFootsteps()
    {
        if (!controller.isGrounded || currentMoveVelocity.magnitude < 0.1f)
        {
            footstepTimer = 0f;
            return;
        }

        float stepInterval;

        if (isCrouching)
        {
            stepInterval = crouchStepInterval;
        }
        else if (isSprinting)
        {
            stepInterval = sprintStepInterval;
        }
        else
        {
            stepInterval = walkStepInterval;
        }

        footstepTimer += Time.deltaTime;

        if (footstepTimer >= stepInterval)
        {
            footstepTimer = 0f;

            if (footstepSounds.Length > 0 && footstepAudioSource != null)
            {
                AudioClip clip = footstepSounds[Random.Range(0, footstepSounds.Length)];
                footstepAudioSource.PlayOneShot(clip);
            }
        }
    }
    private void Awake()
    {
        controller = GetComponent<CharacterController>();
        inputActions = new PlayerInputActions();

        if (look == null)
        {
            look = GetComponent<Look>();
        }

        standingHeight = controller.height;
        standingCenter = controller.center;

        if (cameraTransform != null)
        {
            cameraDefaultPosition = cameraTransform.localPosition;
        }

        currentStamina = maxStamina;

        if (staminaCanvasGroup != null)
        {
            staminaCanvasGroup.alpha = 0f;
        }
    }
    private void HandleStamina()
    {
        if (isSprinting)
        {
            currentStamina -= staminaDrainRate * Time.deltaTime;
            currentStamina = Mathf.Max(currentStamina, 0f);

            if (currentStamina <= 0f)
            {
                sprintLocked = true;
                isSprinting = false;
            }
        }
        else
        {
            if (currentMoveVelocity.magnitude < 0.1f)
            {
                currentStamina += idleRegenRate * Time.deltaTime;
            }
            else
            {
                currentStamina += walkingRegenRate * Time.deltaTime;
            }

            currentStamina = Mathf.Min(currentStamina, maxStamina);

            if (sprintLocked && currentStamina >= staminaRecoveryThreshold)
            {
                sprintLocked = false;
            }
        }
    }
    private void UpdateStaminaUI()
    {
        if (staminaSlider != null)
        {
            staminaSlider.maxValue = maxStamina;
            staminaSlider.value = currentStamina;
        }

        if (staminaCanvasGroup != null)
        {
            float targetAlpha = currentStamina < maxStamina ? visibleStaminaAlpha : 0f;

            staminaCanvasGroup.alpha = Mathf.MoveTowards(staminaCanvasGroup.alpha, targetAlpha, staminaFadeSpeed * Time.deltaTime);
        }
    }

    private void OnEnable()
    {
        inputActions.Player.Enable();
    }

    private void OnDisable()
    {
        inputActions.Player.Disable();
    }

    public void ApplyKnockback(Vector3 attackerPosition)
    {
        Vector3 direction = transform.position - attackerPosition;
        direction.y = 0f;
        direction.Normalize();

        knockbackVelocity = direction * knockbackForce;

        if (look != null)
        {
            look.ApplyKnockbackCamera(direction);
        }
    }

    public void UpdatePlayerMovement()
    {
        HandleFootsteps();
        HandleStamina();
        UpdateStaminaUI();
        isGrounded = controller.isGrounded;

        if (isGrounded && velocity.y < 0)
        {
            velocity.y = -2f;
        }

        if (inputActions.Player.Crouch.WasPressedThisFrame())
        {
            isCrouching = !isCrouching;

            if (isCrouching)
            {
                controller.height = crouchHeight;
                controller.center = new Vector3(standingCenter.x, standingCenter.y - (standingHeight - crouchHeight) / 2f, standingCenter.z);

            }
            else
            {
                controller.height = standingHeight;
                controller.center = standingCenter;
            }
        }

        if (cameraTransform != null)
        {
            Vector3 targetCameraPosition = cameraDefaultPosition;

            if (isCrouching)
            {
                targetCameraPosition.y -= crouchCameraOffset;
            }

            cameraTransform.localPosition = Vector3.Lerp(cameraTransform.localPosition, targetCameraPosition, Time.deltaTime * crouchSmoothness);
        }

        isSprinting = !isCrouching && inputActions.Player.Sprint.IsPressed() && !sprintLocked && currentStamina > 0f;

        HandleStamina();

        float currentSpeed;

        if (isCrouching)
        {
            currentSpeed = crouchSpeed;
        }
        else if (isSprinting)
        {
            currentSpeed = sprintSpeed;
        }
        else
        {
            currentSpeed = walkSpeed;
        }

        Vector2 moveInput = inputActions.Player.Move.ReadValue<Vector2>();

        Vector3 move = transform.right * moveInput.x + transform.forward * moveInput.y;
        move = Vector3.ClampMagnitude(move, 1f);

        Vector3 targetVelocity = move * currentSpeed;

        float currentAcceleration = moveInput.magnitude > 0.1f ? acceleration : deceleration;

        currentMoveVelocity = Vector3.MoveTowards(currentMoveVelocity, targetVelocity, currentAcceleration * Time.deltaTime);

        knockbackVelocity = Vector3.Lerp(knockbackVelocity, Vector3.zero, knockbackResistance * Time.deltaTime);

        controller.Move((currentMoveVelocity + knockbackVelocity) * Time.deltaTime);

        if (isGrounded)
        {
            coyoteTimeCounter = coyoteTime;
        }
        else
        {
            coyoteTimeCounter -= Time.deltaTime;
        }

        if (inputActions.Player.Jump.WasPressedThisFrame())
        {
            jumpBufferCounter = jumpBufferTime;
        }
        else
        {
            jumpBufferCounter -= Time.deltaTime;
        }

        if (!isCrouching && coyoteTimeCounter > 0f && jumpBufferCounter > 0f)
        {
            velocity.y = Mathf.Sqrt(jumpHeight * -2f * gravity);
            coyoteTimeCounter = 0f;
            jumpBufferCounter = 0f;
        }

        velocity.y += gravity * Time.deltaTime;
        controller.Move(velocity * Time.deltaTime);
    }
}
