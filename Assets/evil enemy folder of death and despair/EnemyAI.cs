using System.Collections;
using UnityEngine;
using UnityEngine.AI;

public class EnemyAI : MonoBehaviour
{
    [Header("References")]
    public Transform target;

    [Header("Patrol Settings")]
    public Transform[] patrolPoints; // Multiple patrol points
    private int currentPatrolIndex = 0;

    private NavMeshAgent ai;
    private Animator anim;
    private float distanceToTarget;
    private Coroutine idleToPatrol;
    private Coroutine idleAtPatrolPointCoroutine;

    // Enemy FSM
    private enum EnemyState { Idle, Patrol, Chase, Attack }
    private EnemyState enemyState;

    void Start()
    {
        ai = GetComponent<NavMeshAgent>();
        anim = GetComponent<Animator>();
        enemyState = EnemyState.Idle;

        if (target != null)
            distanceToTarget = Vector3.Distance(target.position, transform.position);
    }

    // Coroutine to switch from Idle (start) to Patrol after 8 seconds
    private IEnumerator SwitchToPatrol()
    {
        yield return new WaitForSeconds(8f); // <-- Changed from 5s to 8s
        enemyState = EnemyState.Patrol;
        idleToPatrol = null;
    }

    // Coroutine to idle at each patrol point
    private IEnumerator IdleAtPatrolPoint()
    {
        SwitchState(0); // Idle animation
        ai.SetDestination(transform.position); // Stop moving
        yield return new WaitForSeconds(2f); // Wait 2 seconds at patrol point
        currentPatrolIndex = (currentPatrolIndex + 1) % patrolPoints.Length;
        idleAtPatrolPointCoroutine = null; // Reset coroutine
    }

    // Switch animation state
    private void SwitchState(int newState)
    {
        if (anim.GetInteger("State") != newState)
            anim.SetInteger("State", newState);
    }

    void Update()
    {
        if (target != null)
            distanceToTarget = Vector3.Distance(target.position, transform.position);

        switch (enemyState)
        {
            case EnemyState.Idle:
                SwitchState(0); // Idle animation
                ai.SetDestination(transform.position); // Stay in place

                if (idleToPatrol == null)
                    idleToPatrol = StartCoroutine(SwitchToPatrol());
                break;

            case EnemyState.Patrol:
                if (patrolPoints.Length == 0)
                    break;

                float distanceToPatrolPoint = Vector3.Distance(patrolPoints[currentPatrolIndex].position, transform.position);

                if (distanceToPatrolPoint > 2f)
                {
                    SwitchState(1); // Walk animation
                    ai.SetDestination(patrolPoints[currentPatrolIndex].position);
                }
                else if (idleAtPatrolPointCoroutine == null)
                {
                    // Idle briefly at patrol point before moving to next
                    idleAtPatrolPointCoroutine = StartCoroutine(IdleAtPatrolPoint());
                }

                // Check if target is in range to chase
                if (distanceToTarget <= 15f)
                    enemyState = EnemyState.Chase;

                break;

            case EnemyState.Chase:
                SwitchState(2); // Run animation
                if (target != null)
                    ai.SetDestination(target.position);

                if (distanceToTarget <= 5f)
                    enemyState = EnemyState.Attack;
                else if (distanceToTarget > 15f)
                    enemyState = EnemyState.Idle;

                break;

            case EnemyState.Attack:
                SwitchState(3); // Attack animation
                ai.SetDestination(transform.position); // Stop moving

                if (distanceToTarget > 5f && distanceToTarget <= 15f)
                    enemyState = EnemyState.Chase;
                else if (distanceToTarget > 15f)
                    enemyState = EnemyState.Idle;

                break;

            default:
                break;
        }
    }
}