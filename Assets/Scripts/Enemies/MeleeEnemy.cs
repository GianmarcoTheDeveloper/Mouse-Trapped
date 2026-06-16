using NUnit.Framework;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MeleeEnemy : BaseEnemy, IPatroller, IDamageable
{
    public PatrolPath patrolPath { get; set; }

    public float waitTime;
    public void SetPatrolPath(PatrolPath _patrolPath)
    {
        patrolPath = _patrolPath;
    }


    public override void Attack()
    {

    }

    public override void Chase()
    {

    }

    public override void Death()
    {

    }


    public override IEnumerator Idle()
    {
        Debug.Log("Starting To Idle");
        isIdling = true;
        yield return new WaitForSeconds(waitTime);
        Debug.Log("Resuming Patrol to point" + patrolPath.currentNode.name);
        isIdling = false;
    }

    public override void Guard()
    {

    }

    public bool Patrol()
    {
        waitTime = 0;
        Debug.Log(agent.isOnNavMesh);
        if (Vector3.Distance(transform.position, patrolPath.currentNode.transform.position) > agent.stoppingDistance)
        {
            agent.SetDestination(patrolPath.currentNode.transform.position);
            return false;
        }

        patrolPath.GetNextPoint();
        
        if (patrolPath.currentNode.waitTime > 0)
        {
            waitTime = patrolPath.currentNode.waitTime;
            return true;
        }


        return false;

    }
}

