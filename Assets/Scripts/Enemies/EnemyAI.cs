using UnityEngine;

public class EnemyAI : MonoBehaviour
{
    private EnemyPerception perception;

    private void Start()
    {
        perception = GetComponentInChildren<EnemyPerception>();
    }


}
