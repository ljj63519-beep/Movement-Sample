using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerWallJumpState : PlayerState
{
    public PlayerWallJumpState(PlayerController controller, PlayerStateMachine stateMachine)
        : base(controller, stateMachine) { }
    public override void Enter()
    {
        // 根据墙面法线(WallNormal)计算反弹向量
        Vector3 jumpDirection = (controller.WallNormal * controller.wallJumpSidespeedModify) + (Vector3.up * controller.wallJumpUpspeedModify);
        controller.Velocity += jumpDirection;
        Debug.DrawRay(controller.transform.position, jumpDirection, Color.blue);
    }
    public override void LogicUpdate()
    {
        // 完成登墙跳初始冲量后立刻切换到空中下落状态
        stateMachine.ChangeState(controller.AirborneState);
    }
}
