using UnityEngine;
using UnityEngine.AI;

public class EnemyAnimation : MonoBehaviour
{
    private Animator animator;
    private NavMeshAgent agent;

    private Vector2 lastDirection = Vector2.down;

    private void Awake()
    {
        animator = GetComponent<Animator>();
        agent = GetComponent<NavMeshAgent>();
    }

    private void Update()
    {
        Vector2 movement = new Vector2(
            agent.velocity.x,
            agent.velocity.y
        );

        if (movement.sqrMagnitude > 0.01f)
        {
            movement.Normalize();

            animator.SetFloat("InputX", movement.x);
            animator.SetFloat("InputY", movement.y);

            lastDirection = movement;
        }

        // animator.SetFloat("LastinputX", lastDirection.x);
        // animator.SetFloat("LastinputY", lastDirection.y);
    }
}