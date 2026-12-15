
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

    // Tracks whether the interact button has been pressed
    public bool InteractPressed { get; private set; }

    // Tracks whether the pause button has been pressed
    public bool PausePressed { get; private set; }

    // Tracks whether the reload button has been pressed
    public bool ReloadPressed { get; private set; }

    // Tracks whether the sprint button has been pressed
    public bool SprintHeld { get; private set; }

    private PlayerInput playerInput;

    private InputAction moveAction;
    private InputAction aimAction;
    private InputAction pointAction;

    private InputAction shootAction;

    private InputAction switchWeaponAction;

    // Reference to the interact input action from input system
    private InputAction interactAction;

    // Reference to the pause input action from input system
    private InputAction pauseAction;

    // Reference to the reload input action from input system
    private InputAction reloadAction;

    // Reference to the sprint input action from input system
    private InputAction sprintAction;

    private void Awake()
    {
        playerInput = GetComponent<PlayerInput>();

        moveAction = playerInput.actions["Move"];
        aimAction = playerInput.actions["Aim"];
        pointAction = playerInput.actions["Point (Mouse Aim)"];
        shootAction = playerInput.actions["Shoot"];
        switchWeaponAction = playerInput.actions["SwitchWeapon"];

        // Get the interact, pause, reload, and sprint actions from players input action asset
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

        // Check if the interact, pause, reload, and sprint buttons were pressed
        InteractPressed = interactAction.WasPressedThisFrame();
        PausePressed = pauseAction.WasPressedThisFrame();
        ReloadPressed = reloadAction.WasPressedThisFrame();
        SprintHeld = sprintAction.IsPressed();

        UsingKeyboardMouse = playerInput.currentControlScheme == "Keyboard&Mouse";
    }
}
