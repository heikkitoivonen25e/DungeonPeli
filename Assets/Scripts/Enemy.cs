using UnityEngine;
using UnityEngine.AI;

public class Enemy : MonoBehaviour
{
    NavMeshAgent _agent;
    GameObject _target;
    [SerializeField] private GameManager _gameManager;
    [SerializeField] public bool _active = true;
    [SerializeField] private Transform _resetPosition;
    [SerializeField] private EnemySpeed _enemySpeed;
    [SerializeField] private Animator animator;

    void Awake()
    {
        _agent = GetComponent<NavMeshAgent>();

        _agent.updateRotation = false;
        _agent.updateUpAxis = false;

        _enemySpeed = GetComponent<EnemySpeed>();
    }

    void OnEnable()
    {
        _gameManager.onReset += ResetEnemy;
    }

    void OnDisable()
    {
        _gameManager.onReset -= ResetEnemy;
    }

    void Start()
    {
        _target = GameObject.FindGameObjectWithTag("Player");
    }

    public void PlaySlowAnimation()
    {
        animator.SetTrigger("Slow");
    }

    void Update()
    {
        _agent.SetDestination(_target.transform.position);
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Player") && _active)
        {
            Debug.Log("Player hit!");
            _gameManager.ResetMap();
        }
    }

    void ResetEnemy()
    {
        Debug.Log("Resetting enemy...");
        _active = false;
        _agent.enabled = false;
        transform.position = _resetPosition.position;
        _active = true;
        _agent.enabled = true;
        _agent.speed = _enemySpeed._startingSpeed;
    }




}
