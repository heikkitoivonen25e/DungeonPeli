using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.AI;

// Tästä scirptistä tuli käytännössä meiän playercontroller.

public class InputManager : MonoBehaviour
{
    public static Vector2 Movement;
    private PlayerInput _playerInput;
    private InputAction _moveAction;
    private InputAction _interactAction;
    [SerializeField] private PlayerController _playerController;
    [SerializeField] private Enemy _enemyController;
    private Controls controls;
    [SerializeField] private NavMeshAgent _enemy;

    private void Awake()
    {
        controls = new Controls();
        _playerInput = GetComponent<PlayerInput>();
        _moveAction = _playerInput.actions.FindAction("Move", false);
        _interactAction = _playerInput.actions.FindAction("Interact", false);
        // _moveAction = _playerInput.actions["Move"];
        // _interactAction = _playerInput.actions["Interact"];
        

    }

    
    private void OnEnable()
    {
        // _interactAction.performed += OnInteractPerformed;
        if (_interactAction != null)
        {
            _interactAction.performed += OnInteractPerformed;
            Debug.Log("Interact callback subscribed.");
        }
        controls.Player.Slow.performed += OnSlow;
        controls.Player.Enable();

    }

        private void OnDisable()
    {
        _interactAction.performed -= OnInteractPerformed;
        controls.Player.Slow.performed -= OnSlow;
        controls.Player.Disable();
    }

    private void Update()
    {
        Movement = _moveAction.ReadValue<Vector2>();
    }

    public void OnSlow(InputAction.CallbackContext context)
    {
        Debug.Log("Slow action performed!");
        _playerController.Slow(); // Call the Slow method on the Enemy script
    }



    private void OnInteractPerformed(InputAction.CallbackContext ctx)
    {
        Debug.Log("INTERACT CALLBACK FIRED!");

        if (_playerController != null)
            _playerController.Interact();
        else
            Debug.LogError("PlayerController component not found!");
    }
}
