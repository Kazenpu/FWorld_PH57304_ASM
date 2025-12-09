using System.Collections;
using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(NavMeshAgent))]
public class AITarget : MonoBehaviour
{
    [Header("Target & Distances")]
    public Transform target;
    public float runDistance = 8f;
    public float attackDistance = 1f;
    public float patrolRadius = 4f;

    [Header("Knockback Settings")]
    public float knockbackDuration = 0.3f;
    public float knockbackDistance = 3f;

    private NavMeshAgent agent;
    private Animator animator;
    private Vector3 startPosition;
    private bool isKnockback = false;

    void Start()
    {
        agent = GetComponent<NavMeshAgent>();
        animator = GetComponent<Animator>();
        startPosition = transform.position;
        agent.stoppingDistance = attackDistance;
    }

    void Update()
    {
        if (isKnockback) return; // tạm dừng AI khi knockback

        if (target == null) return;

        float distance = Vector3.Distance(transform.position, target.position);

        if (distance <= attackDistance)
        {
            agent.isStopped = true;
            animator.SetBool("isAttacking", true);
            animator.SetBool("isChasing", false);
            animator.SetBool("isWalking", false);
        }
        else if (distance <= runDistance)
        {
            agent.isStopped = false;
            agent.SetDestination(target.position);
            animator.SetBool("isChasing", true);
            animator.SetBool("isAttacking", false);
            animator.SetBool("isWalking", false);
        }
        else
        {
            Patrol();
        }
    }

    void Patrol()
    {
        if (!agent.pathPending && agent.remainingDistance <= agent.stoppingDistance)
        {
            Vector3 randomPoint = startPosition + Random.insideUnitSphere * patrolRadius;
            NavMeshHit hit;
            if (NavMesh.SamplePosition(randomPoint, out hit, patrolRadius, NavMesh.AllAreas))
            {
                agent.SetDestination(hit.position);
                animator.SetBool("isWalking", true);
                animator.SetBool("isChasing", false);
                animator.SetBool("isAttacking", false);
            }
        }
    }

    public void ApplyKnockback(Vector3 attackerPosition)
    {
        if (isKnockback) return;

        Vector3 direction = (transform.position - attackerPosition).normalized;
        direction.y = 0;

        StartCoroutine(KnockbackCoroutine(direction));
    }

    IEnumerator KnockbackCoroutine(Vector3 direction)
    {
        isKnockback = true;
        agent.isStopped = false;

        float elapsed = 0f;
        while (elapsed < knockbackDuration)
        {
            agent.Move(direction * knockbackDistance * Time.deltaTime / knockbackDuration);
            elapsed += Time.deltaTime;
            yield return null;
        }

        isKnockback = false;

        // Tiếp tục chase target
        if (target != null)
            agent.SetDestination(target.position);
    }
}
