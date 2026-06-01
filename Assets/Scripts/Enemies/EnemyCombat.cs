using UnityEngine;
using UnityEngine.Rendering;

public class EnemyCombat : MonoBehaviour
{
    [SerializeField] SphereCollider AttackRange;
    public bool inAttackRange { get; private set; }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            inAttackRange = true;
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            inAttackRange = false;
        }
    }
}
