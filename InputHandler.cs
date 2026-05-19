using UnityEngine;
using UnityEngine.InputSystem;

public class InputHandler : MonoBehaviour
{
    public static InputHandler instance;
    private Controls controls;
    
    [Header("Swipe Settings")]
    [SerializeField] private float minSwipeDistance = 50f; 

    private Vector2 startingPointerPosition;
    private Vector2 swipeDirectionOutput;
    private bool isTrackingSwipe = false;

    private void Awake()
    {
        if (instance != null && instance != this)
        {
            Destroy(gameObject);
            return;
        }
        instance = this;
        controls = new Controls();
    }

    private void OnEnable()
    {
        controls.Player.Enable();
        controls.Player.contact.started += OnContactStarted;
        controls.Player.contact.canceled += OnContactEnded;
    }

    private void OnDisable()
    {
        if (controls != null)
        {
            controls.Player.contact.started -= OnContactStarted;
            controls.Player.contact.canceled -= OnContactEnded;
            controls.Player.Disable();
        }
    }

    private void OnContactStarted(InputAction.CallbackContext context)
    {
        if (Pointer.current == null) return;
        startingPointerPosition = Pointer.current.position.ReadValue();
        isTrackingSwipe = true;
    }

    private void OnContactEnded(InputAction.CallbackContext context)
    {
        if (!isTrackingSwipe || Pointer.current == null) return;

        Vector2 endingPointerPosition = Pointer.current.position.ReadValue();
        Vector2 swipeVector = endingPointerPosition - startingPointerPosition;

        if (swipeVector.magnitude >= minSwipeDistance)
        {
            swipeVector.Normalize();

            // Strict Axis Isolation: Whichever axis is dominant gets 1 or -1, the other is forced to 0
            if (Mathf.Abs(swipeVector.x) > Mathf.Abs(swipeVector.y))
            {
                swipeDirectionOutput = new Vector2(Mathf.Sign(swipeVector.x), 0f); 
            }
            else 
            {
                swipeDirectionOutput = new Vector2(0f, Mathf.Sign(swipeVector.y)); 
            }
        }
        isTrackingSwipe = false;
    }

    public Vector2 GetMovementInput()
    {
        // Poll keyboard
        Vector2 keyboardInput = controls.Player.move.ReadValue<Vector2>();
        if (keyboardInput != Vector2.zero)
        {
            // Lock keyboard to a single dominant direction to prevent diagonal WASD input
            if (Mathf.Abs(keyboardInput.x) > Mathf.Abs(keyboardInput.y))
            {
                return new Vector2(Mathf.Sign(keyboardInput.x), 0f);
            }
            else
            {
                return new Vector2(0f, Mathf.Sign(keyboardInput.y));
            }
        }

        // Return and flush swipe
        Vector2 currentSwipe = swipeDirectionOutput;
        swipeDirectionOutput = Vector2.zero; 
        return currentSwipe;
    }
}