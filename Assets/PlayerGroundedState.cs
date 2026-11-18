using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerGroundedState : PlayerState
{
    public PlayerGroundedState(PlayerController controller, PlayerStateMachine stateMachine)
        : base(controller, stateMachine) { }
    public override void LogicUpdate()
    {
        if (controller.JumpPressed)
        {
            controller.JumpPressed = false;
            controller.Velocity.y = controller.jumpspeedModify;
            stateMachine.ChangeState(controller.AirborneState);
            return;
        }
        if (!controller.IsGrounded)
        {
            stateMachine.ChangeState(controller.AirborneState);
            return;
        }
    }
    public override void PhysicsUpdate()
    {
        // 计算斜面移动速度 (保留你原有的 ProjectOnPlane 算法)
        Vector3 targetVelocity = Vector3.ProjectOnPlane(controller.InputDir, controller.GroundNormal).normalized;
        controller.Velocity = targetVelocity * controller.m_speedModify;

        // 执行地表吸附
        controller.SnapToGround();
    }
}
