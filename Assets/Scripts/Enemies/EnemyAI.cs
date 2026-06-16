using Unity.VisualScripting;
using UnityEditor.Experimental.GraphView;
using UnityEngine;

public class EnemyAI : MonoBehaviour
{
    private EnemyPerception perception;
    private EnemyCombat combatSense;
    private BaseEnemy enemy;
    private IPatroller patroller;
    private EnemyState lastState;

    private Coroutine idleCoroutine;
    private bool isDead;
    private void Start()
    {
        perception = GetComponentInChildren<EnemyPerception>();
        combatSense = GetComponentInChildren<EnemyCombat>();
        enemy = GetComponent<BaseEnemy>();
        isDead = false;


       patroller = enemy.GetComponent<IPatroller>();
    }

    private void Update()
    {
        if (isDead) return;

        if (enemy.health <= 0)
        {

            HandleDead();
            return;
        }

        if (enemy.stateMachine.currentState != lastState)
        {
            OnStateChanged(enemy.stateMachine.currentState);
            lastState = enemy.stateMachine.currentState;
        }


        UpdateState();
    }


    private void UpdateState()
    {
        switch (enemy.stateMachine.currentState)
        {
            case EnemyState.Patrol:
                HandlePatrol();
                break;
            case EnemyState.Attack:
                HandleAttack();
                break;
            case EnemyState.Guard:
                HandleGuard();
                break;
            case EnemyState.Chase:
                HandleChase();
                break;
            case EnemyState.Dead:
                HandleDead();
                break;
            case EnemyState.Idle:
                HandleIdle();
                break;
            default:
                break;
        }
    }

    private void OnStateChanged(EnemyState newState)
    {
       Debug.Log("Enemy is currently: "+newState.ToString());

        switch (newState)
        {   
            case EnemyState.Idle :
                if (idleCoroutine != null)
                {
                    StopCoroutine(idleCoroutine);
                    idleCoroutine = null;
                }

                idleCoroutine = StartCoroutine(enemy.Idle());
                break;
        }
    }



    private void HandlePatrol()
    {
        if (patroller != null && !perception.canSeeTarget)
        {
            if (patroller.Patrol())
            {
                enemy.stateMachine.SetState(EnemyState.Idle);
            }
        }
        else if (perception.canSeeTarget && !combatSense.inAttackRange)
        {
            enemy.stateMachine.SetState(EnemyState.Chase);
        }
        else
        {
            enemy.stateMachine.SetState(EnemyState.Attack);
        }
    }
    private void HandleAttack()
    {
        if (perception.canSeeTarget && combatSense.inAttackRange)
        {
            enemy.Attack();
        }
        else if (!combatSense.inAttackRange && perception.canSeeTarget)
        {
            enemy.stateMachine.SetState(EnemyState.Chase);
        }
    }
    private void HandleGuard()
    {
        //Think of logic for WHEN an enemy should guard
        //(Maybe raycast to check when player is in attack state?)
        
        enemy.Guard();
    }

    private void HandleChase()
    {

        if (!perception.canSeeTarget)
        {
            enemy.stateMachine.SetState(enemy.enemyStats.defaultState);
            return;
        }
        else if (perception.canSeeTarget && combatSense.inAttackRange)
        {
            enemy.stateMachine.SetState(EnemyState.Attack);
            return;
        }

        enemy.Chase();

    }

    private void HandleDead()
    {
        if (isDead) return;

        isDead = true;
        StopAllCoroutines();

        enemy.Death();

        GetComponent<Collider>().enabled = false;
        enabled = false;

        Destroy(gameObject,2f);

    }
    private void HandleIdle()
    {

        if (perception.canSeeTarget)
        {
            enemy.stateMachine.SetState(EnemyState.Chase);
            return;
        }
        else if (!enemy.isIdling)
        {
            enemy.stateMachine.SetState(EnemyState.Patrol);
        }

    }
}
