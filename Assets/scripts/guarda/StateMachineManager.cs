using System;
using System.Collections.Generic;
using UnityEngine;

// Gerenciador de fsm
public abstract class StateMachineManager<EState> : MonoBehaviour where  EState : Enum
{
    protected abstract Dictionary<EState, BaseState<EState>> States { get; set; } // dicionário de estados
    protected BaseState<EState> CurrentState;  
    protected abstract EState StartingStateKey { get; }

    //transição de estados
    private void TransitionToState(EState nextStateKey)
    {
        CurrentState.ExitState();
        CurrentState = States[nextStateKey];
        CurrentState.EnterState();
    }
    
    void Start()
    {
        
        CurrentState = States[StartingStateKey];
        foreach (var state in States)
        {
            state.Value.MyFsm = this;
        }
        CurrentState.EnterState();
        
    }

    protected virtual void Update()
    {
        var nextStateKey = CurrentState.GetNextState();
        if (nextStateKey.Equals(CurrentState.StateKey))
        {
            CurrentState.UpdateState();    
        }
        else
        {
            TransitionToState(nextStateKey);
        }
        
    }

    void FixedUpdate()
    {
        CurrentState.FixedUpdate();
    }

    private void LateUpdate()
    {
        CurrentState.LateUpdate();
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        CurrentState.OnTriggerEnter2D(other);
    }

    private void OnTriggerStay2D(Collider2D other)
    {
        CurrentState.OnTriggerStay2D(other);
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        CurrentState.OnTriggerExit2D(other);
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        CurrentState.OnCollisionEnter2D(collision);
    }

    private void OnCollisionStay2D(Collision2D collision)
    {
        CurrentState.OnCollisionStay2D(collision);
    }

    private void OnCollisionExit2D(Collision2D collision)
    {
        CurrentState.OnCollisionExit2D(collision);
    }
}
