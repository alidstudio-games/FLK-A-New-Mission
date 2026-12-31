using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(CharacterController))]
public class PlayerMovement : MonoBehaviour
{
    private GameManager gameManager;
    private bool inputActionsEnabled;

    [SerializeField] private Weapon currentWeapon;
    [SerializeField] private Camera aimCamera;

    private CharacterController controller;
    private InputSystem_Actions inputActions;

    private InputAction moveAction;
    private InputAction aimPositionAction;
    private InputAction jumpAction;
    private InputAction fireAction;

    [SerializeField] private float movingSpeed = 5f;
    [SerializeField] private float rotationSpeed = 50f;
    [SerializeField] private float jumpSpeed = 8f;
    [SerializeField] private float acceleration = 20f;
    [SerializeField] private float gravityMultiplier = 2f;

    private Vector3 currentPlanarVelocity;
    private float verticalVelocity;

    private Animator animator;

    private void Awake()
    {
        gameManager = GameObject.Find("Game Manager")?.GetComponent<GameManager>();
        controller = GetComponent<CharacterController>();
        inputActions = new InputSystem_Actions();
        animator = GetComponentInChildren<Animator>();
    }

    private void OnEnable()
    {
        if (inputActions != null)
        {
            moveAction = inputActions.Player.Move;
            aimPositionAction = inputActions.Player.AimPosition;
            jumpAction = inputActions.Player.Jump;
            fireAction = inputActions.Player.Fire;

            if (!CheckInputActionsNull())
            {
                return;
            }

            moveAction.Enable();
            aimPositionAction.Enable();
            jumpAction.Enable();
            fireAction.Enable();

            inputActionsEnabled = true;
        }

        if (currentWeapon != null)
        {
            currentWeapon.BulletFired += PlayShootAnimation;
        }
    }

    private void Update()
    {
        if (gameManager == null || gameManager.isPaused)
        {
            return;
        }

        if (gameManager.isGameOver)
        {
            if (inputActionsEnabled)
            {
                DisableInputActions();
            }

            currentPlanarVelocity = Vector3.zero;
            verticalVelocity = 0f;
            return;
        }

        ManagePlayerJump();
        ManagePlayerMovement();
        ManagePlayerRotation();
        ManageFireInput();
    }

    private void OnDisable()
    {
        if (currentWeapon != null)
        {
            currentWeapon.BulletFired -= PlayShootAnimation;
        }

        DisableInputActions();

        currentPlanarVelocity = Vector3.zero;
        verticalVelocity = 0f;
    }

    private void DisableInputActions()
    {
        if (inputActions == null || !inputActionsEnabled)
        {
            return;
        }

        if (!CheckInputActionsNull())
        {
            return;
        }

        moveAction.Disable();
        aimPositionAction.Disable();
        jumpAction.Disable();
        fireAction.Disable();

        inputActionsEnabled = false;
    }

    private bool CheckInputActionsNull()
    {
        if (moveAction == null ||
            aimPositionAction == null ||
            jumpAction == null ||
            fireAction == null)
        {
            Debug.LogError(
                "One or more input actions are not assigned in the InputSystem_Actions."
            );

            return false;
        }

        return true;
    }

    private void OnDestroy()
    {
        inputActions?.Dispose();
    }

    private void ManagePlayerMovement()
    {
        if (controller.isGrounded && verticalVelocity < 0f)
        {
            verticalVelocity = -2f;
        }

        verticalVelocity += Physics.gravity.y *
                            gravityMultiplier *
                            Time.deltaTime;

        Vector2 input = Vector2.ClampMagnitude(
            moveAction.ReadValue<Vector2>(),
            1f
        );

        Vector3 direction = new Vector3(input.x, 0f, input.y);
        Vector3 targetVelocity = direction * movingSpeed;

        currentPlanarVelocity = Vector3.MoveTowards(
            currentPlanarVelocity,
            targetVelocity,
            acceleration * Time.deltaTime
        );

        Vector3 velocity = currentPlanarVelocity +
                           Vector3.up * verticalVelocity;

        if (animator != null)
        {
            bool isRunning = input.sqrMagnitude > 0.015f ||
                             currentPlanarVelocity.sqrMagnitude > 0.015f;

            animator.SetBool("IsRunning", isRunning);
        }

        controller.Move(velocity * Time.deltaTime);
    }

    private void ManagePlayerRotation()
    {
        Vector2 screenPosition = aimPositionAction.ReadValue<Vector2>();
        Ray ray = aimCamera.ScreenPointToRay(screenPosition);

        if (Physics.Raycast(ray, out RaycastHit hit))
        {
            Vector3 direction = hit.point - transform.position;
            direction.y = 0f;

            if (direction.sqrMagnitude > 0.001f)
            {
                Quaternion targetRotation = Quaternion.LookRotation(direction);
                float degreesDelta = rotationSpeed * Time.deltaTime;

                transform.rotation = Quaternion.RotateTowards(
                    transform.rotation,
                    targetRotation,
                    degreesDelta
                );
            }
        }
    }

    private void ManagePlayerJump()
    {
        if (controller.isGrounded && jumpAction.WasPressedThisFrame())
        {
            verticalVelocity = jumpSpeed;
        }
    }

    private void ManageFireInput()
    {
        if (currentWeapon != null && fireAction.IsPressed())
        {
            currentWeapon.Shoot();
        }
    }

    private void PlayShootAnimation()
    {
        if (animator != null)
        {
            animator.SetTrigger("Shoot");
        }
    }
}