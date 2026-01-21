using UnityEngine;
using UnityEngine.AI;
using System.Collections;

public class EnemyAI : MonoBehaviour
{
    public Transform target;
    public Transform patrolPoint;

    private NavMeshAgent ai;
    private Animator anim;

    private float distanceToTarget;
    private Coroutine idleToPatrol;

    public enum EnemyState
    {
        Idle,
        Patrol,
        Chase,
        Attack
    }

    public EnemyState enemyState;

    void Start()
    {
        ai = GetComponent<NavMeshAgent>();
        anim = GetComponent<Animator>();

        enemyState = EnemyState.Idle;
    }

    void Update()
    {
        distanceToTarget = Vector3.Distance(target.position, transform.position);

        switch (enemyState)
        {
            case EnemyState.Idle:
                SwitchState(0);
                ai.SetDestination(transform.position);

                if (idleToPatrol == null)
                    idleToPatrol = StartCoroutine(SwitchToPatrol());
                break;

            case EnemyState.Patrol:
                float distanceToPatrolPoint =
                    Vector3.Distance(patrolPoint.position, transform.position);

                if (distanceToPatrolPoint > 2f)
                {
                    SwitchState(1);
                    ai.SetDestination(patrolPoint.position);
                }
                else
                {
                    SwitchState(0);
                }

                if (distanceToTarget <= 15f)
                    enemyState = EnemyState.Chase;
                break;

            case EnemyState.Chase:
                SwitchState(2);
                ai.SetDestination(target.position);

                if (distanceToTarget <= 5f)
                    enemyState = EnemyState.Attack;
                else if (distanceToTarget > 15f)
                    enemyState = EnemyState.Idle;
                break;

            case EnemyState.Attack:
                SwitchState(3);
                ai.SetDestination(transform.position);

                if (distanceToTarget > 5f && distanceToTarget <= 15f)
                    enemyState = EnemyState.Chase;
                else if (distanceToTarget > 15f)
                    enemyState = EnemyState.Idle;
                break;
        }
    }

    IEnumerator SwitchToPatrol()
    {
        yield return new WaitForSeconds(5f);
        enemyState = EnemyState.Patrol;
        idleToPatrol = null;
    }

    void SwitchState(int newState)
    {
        if (anim.GetInteger("State") != newState)
            anim.SetInteger("State", newState);
    }
}