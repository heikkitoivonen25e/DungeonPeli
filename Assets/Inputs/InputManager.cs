using UnityEngine;
using UnityEngine.InputSystem;

public class InputManager : MonoBehaviour
{
    public static Vector2 Movement;

    private PlayerInput _playerInput;
    private InputAction _moveAction;
    private InputAction _interactAction;
    private InputAction _slowAction;

    [SerializeField] private PlayerController _playerController;

    private void Awake()
    {
        _playerInput = GetComponent<PlayerInput>();

        _moveAction = _playerInput.actions.FindAction("Move");
        _interactAction = _playerInput.actions.FindAction("Interact");
        _slowAction = _playerInput.actions.FindAction("Slow");
    }

    private void OnEnable()
    {
        if (_interactAction != null)
            _interactAction.performed += OnInteractPerformed;

        if (_slowAction != null)
            _slowAction.performed += OnSlowPerformed;
    }

    private void OnDisable()
    {
        if (_interactAction != null)
            _interactAction.performed -= OnInteractPerformed;

        if (_slowAction != null)
            _slowAction.performed -= OnSlowPerformed;

        Movement = Vector2.zero;
    }

    private void Update()
    {
        if (_moveAction != null)
            Movement = _moveAction.ReadValue<Vector2>();
    }

    private void OnSlowPerformed(InputAction.CallbackContext context)
    {
        Debug.Log("Slow action performed!");

        if (_playerController != null)
        {
            _ = _playerController.Slow();
        }
    }

    private void OnInteractPerformed(InputAction.CallbackContext context)
    {
        Debug.Log("Interact action performed!");

        if (_playerController != null)
        {
            _playerController.Interact();
        }
    }
}