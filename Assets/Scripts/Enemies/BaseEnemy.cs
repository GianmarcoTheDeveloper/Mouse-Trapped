using UnityEngine;

public class BaseEnemy : MonoBehaviour,IDamageable
{
    protected EnemyData enemyStats;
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


    public void Damage(int damage)
    {
        health -= damage;
    }

    protected virtual void Attack()
    {

    }

    protected virtual void Guard()
    {

    }
}
