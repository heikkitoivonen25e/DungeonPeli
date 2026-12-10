using UnityEngine;
using System;
using UnityEngine.AI;

public class PlayerController : MonoBehaviour
{
    public float SlowResource => _slowResource;
    public Action OnInteract;
    [SerializeField] private NavMeshAgent _agent;
    [SerializeField] private float _slowResource;
    [SerializeField] private float _maxSlowResource = 3;
    [SerializeField] private Enemy _enemyController;
    [SerializeField] private GameManager _gameManager;
    [SerializeField] private Transform _resetPosition;
    [SerializeField] Animator animator;
    public bool _isStunned = false;

    void OnEnable()
    {
        _gameManager.onReset += Die;
    }

    private void Start()
    {
        _slowResource = _maxSlowResource;
    }

    public void Interact()
    {
        Debug.Log("Pressed F");
        OnInteract?.Invoke();
    }

    public async Awaitable Slow() //hidastaa bossin kokonaan hetkeks, sitten jaktaa hitaasti.
    {
        if (_slowResource <= 0)
        {
            Debug.Log("Not enough slow resource!");
            return;
        }
        animator.SetTrigger("Slow");
        _enemyController._active = false;
        _slowResource -= 1;
        _agent.speed = 0f;
        await Awaitable.WaitForSecondsAsync(3f);
        _enemyController._active = true;
        _agent.speed = 2f;
    }

    public void IncreaseSlowResource(float amount)
    {
        _maxSlowResource += amount;
    }

    void Die()
    {
        Debug.Log("Player died!");
        _slowResource = _maxSlowResource;
        transform.position = _resetPosition.position;
    }

    public async Awaitable Stun(float duration)
    {
        _isStunned = true;
        await Awaitable.WaitForSecondsAsync(duration);
        _isStunned = false;
    }
}
