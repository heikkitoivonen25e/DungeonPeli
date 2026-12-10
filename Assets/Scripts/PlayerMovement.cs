using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    [SerializeField] private float _moveSpeed = 5f;
    [SerializeField] private PlayerController _playerController;

    private Vector2 _movement;
    private Vector2 _lastMovement = Vector2.down;

    private Animator animator;
    private Rigidbody2D _rb;
    float _nextFootStep;

    private void Awake()
    {
        _rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
    }

    private void Update()
    {
        if (_playerController._isStunned)
        {
            _movement = Vector2.zero;
        }
        else
        {
            _movement = InputManager.Movement;
        }

        bool isWalking = _movement.sqrMagnitude > 0.01f;

        animator.SetBool("IsWalking", isWalking);

        if (isWalking)
        {
            animator.SetFloat("InputX", _movement.x);
            animator.SetFloat("InputY", _movement.y);

            HandleWalkingSounds();

            _lastMovement = _movement.normalized;
        }

        animator.SetFloat("LastInputX", _lastMovement.x);
        animator.SetFloat("LastInputY", _lastMovement.y);
    }

    private void FixedUpdate()
    {
        _rb.linearVelocity = _movement * _moveSpeed;
    }

    void HandleWalkingSounds()
    {
        if (Time.time >= _nextFootStep)
        {
            AUDIOMANAGER.Instance.PlayAudio("Footstep");
            _nextFootStep = Time.time + 1f;
        }
    }
}