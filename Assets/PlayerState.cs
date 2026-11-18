using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class PlayerState {
    protected PlayerController controller;
    protected PlayerStateMachine stateMachine;
    public PlayerState(PlayerController controller, PlayerStateMachine stateMachine)
    {
        this.controller = controller;
        this.stateMachine = stateMachine;
    }
    public virtual void Enter()
    {

    }
    public virtual void LogicUpdate() { }
    public virtual void PhysicsUpdate() { }
    public virtual void Exit() { }
}
