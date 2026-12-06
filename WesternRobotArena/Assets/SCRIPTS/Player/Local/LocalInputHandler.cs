
using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(PlayerInput))]
public class LocalInputHandler : MonoBehaviour
{
    public Vector2 InputVector { get; private set; }

    public Vector2 AimVector { get; private set; }

    public Vector2 MousePosition { get; private set; }

    public bool ShootHeld { get; private set; }
    public bool ShootPressed { get; private set; }

    public bool ShootReleased { get; private set; }

    public bool SwitchWeaponPressed { get; private set; }

    public bool UsingKeyboardMouse { get; private set; }

    public bool InteractPressed { get; private set; }

    public bool PausePressed { get; private set; }

    public bool ReloadPressed { get; private set; }

    public bool SprintHeld { get; private set; }

    private PlayerInput playerInput;

    private InputAction moveAction;
    private InputAction aimAction;
    private InputAction pointAction;

    private InputAction shootAction;

    private InputAction switchWeaponAction;

    private InputAction interactAction;

    private InputAction pauseAction;

    private InputAction reloadAction;

    private InputAction sprintAction;

    private void Awake()
    {
        playerInput = GetComponent<PlayerInput>();

        moveAction = playerInput.actions["Move"];
        aimAction = playerInput.actions["Aim"];
        pointAction = playerInput.actions["Point (Mouse Aim)"];
        shootAction = playerInput.actions["Shoot"];
        switchWeaponAction = playerInput.actions["SwitchWeapon"];
        interactAction = playerInput.actions["Interact"];
        pauseAction = playerInput.actions["Pause"];
        reloadAction = playerInput.actions["Reload"];
        sprintAction = playerInput.actions["Sprint"];
    }

    private void Update()
    {
        InputVector = moveAction.ReadValue<Vector2>();
        AimVector = aimAction.ReadValue<Vector2>();
        MousePosition = pointAction.ReadValue<Vector2>();

        ShootHeld = shootAction.IsPressed();
        ShootPressed = shootAction.WasPressedThisFrame();
        ShootReleased = shootAction.WasReleasedThisFrame();
        SwitchWeaponPressed = switchWeaponAction.WasPressedThisFrame();
        InteractPressed = interactAction.WasPressedThisFrame();
        PausePressed = pauseAction.WasPressedThisFrame();
        ReloadPressed = reloadAction.WasPressedThisFrame();
        SprintHeld = sprintAction.IsPressed();

        UsingKeyboardMouse = playerInput.currentControlScheme == "Keyboard&Mouse";
    }
}
