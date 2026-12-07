using UnityEngine;

public enum PlayerState
{
    Walking,
    Sprinting,
    Guarding,
    Healing,
    Dead,
    Idle
}

public class PlayerStateMachine 
{
   public PlayerState currentState { get; private set; }

    private void SetState(PlayerState state)
    {
        if (currentState == state) return;

        currentState = state; 
    }
}
