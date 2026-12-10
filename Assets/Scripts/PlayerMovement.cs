using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    [SerializeField] private float _moveSpeed;
    [SerializeField] private PlayerController _playerController;
    private Vector2 _movement;
    private Animator animator;
    private Rigidbody2D _rb;
    

    private void Awake()
    {
        _rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
    }

    public void Move(InputAction.CallbackContext context)
    {
        animator.SetBool("IsWalking", true);
        
        if (context.canceled)
        {
            animator.SetBool("IsWalking", false);
           

        }

        _movement = context.ReadValue<Vector2>();
        animator.SetFloat("InputX", _movement.x);
        animator.SetFloat("InputY", _movement.y);
    }


    private void Update()
    {
        if (_playerController._isStunned)
        {
            _movement = Vector2.zero;
            _rb.linearVelocity = Vector2.zero;
            return;
        }
        _movement.Set(InputManager.Movement.x, InputManager.Movement.y);
        _rb.linearVelocity = _movement * _moveSpeed;
        bool isWalking2 = _movement.magnitude > 0f;
        animator.SetBool("isWalking2", isWalking2);
    }
    


}
