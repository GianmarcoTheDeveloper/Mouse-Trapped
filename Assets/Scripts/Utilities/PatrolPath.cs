using NUnit.Framework;
using System.Collections.Generic;
using System.Runtime.InteropServices.WindowsRuntime;
using Unity.VisualScripting;
using UnityEngine;

public class PatrolPath : MonoBehaviour
{
    [SerializeField] public List<PatrolNode> patrolPoints;
    [SerializeField] public List<PatrolNode> alternateRoute;

    public PatrolNode currentNode;
    int index;
    bool reversing;

    private void Start()
    {
        currentNode = patrolPoints[0];
        index = 0;
        reversing = false;
    }


    public void GetNextPoint()
    {
        if (!reversing)
        {

            index++;
            currentNode = patrolPoints[index];
            if (currentNode.reversalNode || index >= patrolPoints.Count - 1)
            {
                reversing = true;
                return;
            }

        }
        else
        {


            if (index < 0)
            {
                reversing = false;
                if (alternateRoute.Count > 0)
                    SwapRoutes();
                return;
            }
            currentNode = patrolPoints[index];
            index--;
        }

    }

    private void SwapRoutes()
    {
        List<PatrolNode> tempRoute = patrolPoints;
        patrolPoints = alternateRoute;
        alternateRoute = tempRoute;
    }
}
