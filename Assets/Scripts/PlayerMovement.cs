using System;
using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    [SerializeField] private float _moveSpeed;
    [SerializeField] private PlayerController _playerController;
    private Vector2 _movement;
    private Rigidbody2D _rb;
    

    private void Awake()
    {
        _rb = GetComponent<Rigidbody2D>();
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
    }



}
