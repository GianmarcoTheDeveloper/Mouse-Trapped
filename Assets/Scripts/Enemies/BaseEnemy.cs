using System.Collections;
using UnityEngine;

[RequireComponent(typeof(EnemyAI))]

public class BaseEnemy : MonoBehaviour,IDamageable
{
    public EnemyData enemyStats {  get; private set; }
    public EnemyStateMachine stateMachine {  get; private set; }
    public int health {  get; set; }

    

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

    /// <summary>
    /// returns true if at a patrol point (Functionalities not set up yet, just prepared for later on
    /// </summary>
    /// <returns></returns>
    public virtual bool Patrol()
    {
        return false;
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
        //begin idle animatio
        
        yield return new WaitForSeconds(1); //replace with idle animation wait time

    }
}
