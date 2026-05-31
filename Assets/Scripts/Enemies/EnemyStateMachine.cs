using UnityEngine;
using UnityEngine.InputSystem.XR.Haptics;


public enum EnemyState
{

    Patrol,
    Attack,
    Guard,
    Chase,
    Dead

}

public class EnemyStateMachine
{
    public EnemyState currentState = EnemyState.Patrol;
    

    public void TrySetState(EnemyState state)
    {
       currentState = state;
    }
}
