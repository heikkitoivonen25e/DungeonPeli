using UnityEngine;
using UnityEngine.AI;

public class EnemySpeed : MonoBehaviour
{
    [SerializeField] public float _startingSpeed = 1f;
    [SerializeField] float _maxSpeed = 8f;
    [SerializeField] float _speedIncreaseRate = 0.1f;
    private NavMeshAgent _agent;

    void Start()
    {
        _agent = GetComponent<NavMeshAgent>();

        _agent.speed = _startingSpeed;
    }

    void Update()
    {
        if (_agent.speed < _maxSpeed)
        {
            _agent.speed += _speedIncreaseRate * Time.deltaTime;
            _agent.speed = Mathf.Min(_agent.speed, _maxSpeed);
        }
    }
}
