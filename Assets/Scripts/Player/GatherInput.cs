using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

public class GatherInput : MonoBehaviour
{
    public PlayerInput playerInput;
    private InputActionMap playerMap;
    private InputActionMap uiMap;   

    // Movement Inputs 
    public InputActionReference moveActionRef;
    public InputActionReference verticalActionRef;

    // Context-Sensitive Action (Circle button)
    public InputActionReference contextActionRef;

    // Shoot Action - UPDATED for both press and hold
    public InputActionReference shootActionRef;

    [HideInInspector]
    public float horizontalInput;
    [HideInInspector]
    public float verticalInput;

    // Input States
    [HideInInspector]
    public bool contextPressed;  // For tap detection
    [HideInInspector]
    public bool contextHeld;   // For hold detection (dash)
    [HideInInspector]
    public float contextHoldTime;  // How long context button held

    // UPDATED: Shoot input states
    [HideInInspector]
    public bool shootPressed;      // For single press (projectile weapons)
    [HideInInspector]
    public bool shootHeld;         // For holding (stream weapons)

    // Settings
    public float contextTapThreshold = 0.2f; // Max time for a "tap"

    private void OnEnable()
    {
        // Subscribe to context action events
        if (contextActionRef != null)
        {
            contextActionRef.action.started += OnContextStarted;
            contextActionRef.action.canceled += OnContextCanceled;
        }

        // UPDATED: Subscribe to shoot action for both press and hold
        if (shootActionRef != null)
        {
            shootActionRef.action.started += OnShootStarted;
            shootActionRef.action.canceled += OnShootCanceled;
        }
    }

    private void OnDisable()
    {
        playerMap.Enable();
        // Unsubscribe from events
        if (contextActionRef != null)
        {
            contextActionRef.action.started -= OnContextStarted;
            contextActionRef.action.canceled -= OnContextCanceled;
        }

        if (shootActionRef != null)
        {
            shootActionRef.action.started -= OnShootStarted;
            shootActionRef.action.canceled -= OnShootCanceled;
        }
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        playerMap = playerInput.actions.FindActionMap("Player");
        uiMap = playerInput.actions.FindActionMap("UI");
        playerMap.Enable();
    }

    // Update is called once per frame
    void Update()
    {
        // Continuous inputs (movement)
        horizontalInput = moveActionRef.action.ReadValue<float>();
        verticalInput = verticalActionRef.action.ReadValue<float>();

        // Update context button hold time
        if (contextHeld)
        {
            contextHoldTime += Time.deltaTime;
        }

        // Reset one-frame inputs at the end of each frame
        contextPressed = false;
        shootPressed = false; // Reset shoot press each frame

        // ADD THIS DEBUG:
        bool contextActionIsPressed = contextActionRef?.action?.IsPressed() ?? false;
        bool contextActionWasPressed = contextActionRef?.action?.WasPressedThisFrame() ?? false;

        Debug.Log($"GatherInput Update - Context: IsPressed={contextActionIsPressed}, WasPressed={contextActionWasPressed}");

    }

    // CONTEXT ACTION HANDLERS (Circle Button Equivalent)
    private void OnContextStarted(InputAction.CallbackContext context)
    {
        contextHeld = true;
        contextHoldTime = 0f;
    }

    private void OnContextCanceled(InputAction.CallbackContext context)
    {
        if (contextHoldTime <= contextTapThreshold)
        {
            contextPressed = true;
        }

        contextHeld = false;
        contextHoldTime = 0f;
    }

    // UPDATED: SHOOT ACTION HANDLERS
    private void OnShootStarted(InputAction.CallbackContext context)
    {
        shootPressed = true;  // Detect the initial press
        shootHeld = true;     // Start holding
    }

    private void OnShootCanceled(InputAction.CallbackContext context)
    {
        shootHeld = false;    // Stop holding
    }

    public void DisablePlayerMap()
    {
        playerMap.Disable();
    }
}
