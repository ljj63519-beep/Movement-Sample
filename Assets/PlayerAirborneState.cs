using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerAirborneState : PlayerState
{
    public PlayerAirborneState(PlayerController controller, PlayerStateMachine stateMachine)
           : base(controller, stateMachine) { }
    public override void LogicUpdate()
    {
        // 在空中按下空格，且离墙够近 -> 触发登墙跳！
        if (controller.JumpPressed)
        {
            if (controller.CheckWall(out RaycastHit wallHit))
            {   controller.JumpPressed = false;
                controller.WallNormal = wallHit.normal; // 记录墙法线
                Debug.Log("触发登墙跳");
                stateMachine.ChangeState(controller.WallJumpState);
                return;
            }
            else
            {
                /*Debug.Log("没有检测到墙体");*/
            }
        }
        if (controller.IsGrounded && controller.Velocity.y <= 0)
        {
            controller.JumpPressed = false;
            stateMachine.ChangeState(controller.GroundedState);
            return;
        }
    }
    public override void PhysicsUpdate()
    {
       /* Debug.Log($"进入空中时的初始水平速度: {controller.Velocity.x}, {controller.Velocity.z}");*/
        Vector3 targetHorizontalVel = controller.InputDir * controller.m_speedModify;
        Vector3 currentHorizontalVel = new Vector3(controller.Velocity.x, 0, controller.Velocity.z);
        Vector3 newHorizontalVel = Vector3.MoveTowards(
            currentHorizontalVel,
            targetHorizontalVel,
            controller.airControl * Time.fixedDeltaTime
        );
        controller.Velocity.x = newHorizontalVel.x;
        controller.Velocity.z = newHorizontalVel.z;
        controller.Velocity.y += Physics.gravity.y * Time.fixedDeltaTime;
    }
}
