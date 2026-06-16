using System.Collections.Generic;
using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    [SerializeField] GameObject enemyPrefab;
    [SerializeField] EnemyData enemyData;
    [SerializeField] List<PatrolPath> spawnPoints;


    private void Start()
    {
        SpawnEnemy();
    }

    public void SpawnEnemy()
    {
        foreach (PatrolPath point in spawnPoints)
        {
            EnemyFactory.CreateEnemy(enemyPrefab, enemyData, point.transform.position, enemyPrefab.transform.rotation,point);
        }
    }

}
