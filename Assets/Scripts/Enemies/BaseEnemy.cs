using NUnit.Framework;
using System.Collections;
using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(EnemyAI))]

public class BaseEnemy : MonoBehaviour,IDamageable
{
    public EnemyData enemyStats {  get; private set; }
    public EnemyStateMachine stateMachine {  get; private set; }
    public int health {  get; set; }

    [SerializeField] protected NavMeshAgent agent;

    public bool isIdling;

    private void Awake()
    {
        stateMachine = new EnemyStateMachine();
    }

    public void Initialize(EnemyData _stats)
    {
        enemyStats = _stats;
        health = enemyStats.maxHealth;
    }


    public void TakeDamage(int damage)
    {
        health -= damage;
    }


    public virtual void Attack()
    {

    }

    public virtual void Guard()
    {

    }

    public virtual void Chase()
    {

    }


    public virtual void Death()
    {

    }
    public virtual IEnumerator Idle()
    {
        //begin idle animation
        
        yield return new WaitForSeconds(0); //replace with idle animation wait time

    }
}
