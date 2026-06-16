using NUnit.Framework;
using System.Collections.Generic;
using UnityEngine;

public interface IPatroller
{
    public PatrolPath patrolPath { get; set; }
    bool Patrol();
    
}
