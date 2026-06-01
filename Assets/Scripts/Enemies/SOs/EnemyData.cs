using UnityEngine;

[CreateAssetMenu(fileName = "EnemyData", menuName = "Scriptable Objects/EnemyData")]
public class EnemyData : ScriptableObject
{
    [Header("Stats")]
    [SerializeField] public int maxHealth;
    [SerializeField] public int damage;
    [SerializeField] public float moveSpeed;


    [Header("Functionality")]
    [SerializeField] public bool canPatrol;
    [SerializeField] public bool canGuard;
    [SerializeField] public EnemyState defaultState;
}
