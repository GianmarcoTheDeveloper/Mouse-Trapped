using UnityEngine;
using UnityEngine.InputSystem.XR.Haptics;


public enum EnemyState
{
    Patrol,
    Attack,
    Guard,
    Chase,
    Dead,
    Idle

}

public class EnemyStateMachine
{
    public EnemyState currentState {  get; private set; }
    

    public void SetState(EnemyState newState)
    {
        if (currentState == newState) return;

       currentState = newState;
    }
}
