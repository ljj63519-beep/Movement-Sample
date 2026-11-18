using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(Rigidbody), typeof(CapsuleCollider))]
public class PlayerController : MonoBehaviour
{
    [Header("移动与物理参数")]
    public LayerMask rayCastMask;
    public LayerMask wallMask;            // 墙壁图层
    public float m_speedModify = 5f;//加速度
    public float jumpspeedModify = 8f;          // 地面跳跃加速度
    public float wallJumpUpspeedModify = 8f;    // 登墙跳向上力
    public float wallJumpSidespeedModify = 6f;  // 登墙跳向外蹬力

    [Header("步长和皮肤容错")]
    [SerializeField] public float stepOffset = 0.3f;
    [SerializeField] public float skin = 0.05f;
    [Header("空中控制力")]
    [Tooltip("数值越大，空中转向越灵敏；数值越小，空中越保留原有的惯性滑行")]
    public float airControl = 15f;
    // 内部组件与数据
    public float Height { get; private set; }
    public float Radius { get; private set; }
    public Vector3 InputDir;
    [SerializeField]public Vector3 Velocity;
    public Vector3 GroundNormal = Vector3.up;
    public Vector3 WallNormal;
    public bool IsGrounded { get; private set; }
    public bool JumpPressed { get; set; }

    // 状态机与状态实例
    public PlayerStateMachine StateMachine { get; private set; }
    public PlayerGroundedState GroundedState { get; private set; }
    public PlayerAirborneState AirborneState { get; private set; }
    public PlayerWallJumpState WallJumpState { get; private set; }
    private void Start()
    {
        CapsuleCollider col=GetComponent<CapsuleCollider>();
        Height = col.height;
        Radius=col.radius;
        GetComponent<Rigidbody>().isKinematic = true;
        StateMachine = new PlayerStateMachine();
        GroundedState = new PlayerGroundedState(this, StateMachine);
        AirborneState = new PlayerAirborneState(this, StateMachine);
        WallJumpState = new PlayerWallJumpState(this, StateMachine);
        StateMachine.Initialize(GroundedState);
    }
    private void Update()
    {
        // 1. 在 Update 中实时捕获按键与旋转，确保百分百响应跳跃输入
        InputAndChangeToward();

        // 2. 状态机逻辑更新
        StateMachine.CurrentState.LogicUpdate();
    }

    private void FixedUpdate()
    {
        // 统一地表接地检测
        CheckGrounded();

        // 状态物理更新
        StateMachine.CurrentState.PhysicsUpdate();

        // 前向防穿墙阻挡算法
        PreventWallPenetration();

        // 手动应用速度位移
        transform.position += Velocity * Time.fixedDeltaTime;
    }
    public void InputAndChangeToward() {
        // 读取原始按键输入
        float x = Input.GetAxis("Horizontal");
        float z = Input.GetAxis("Vertical");

        // 获取相机的前向与右向向量（忽略 Y 轴高度）
        Vector3 camForward = Camera.main.transform.forward;
        Vector3 camRight = Camera.main.transform.right;
        camForward.y = 0;
        camRight.y = 0;
        camForward.Normalize();
        camRight.Normalize();

        // 转换输入方向为相对于相机的视口方向
        InputDir = (camForward * z + camRight * x).normalized;
        // 按键与逻辑更新...
        if (Input.GetButtonDown("Jump"))
        {
            JumpPressed = true;
        }
        //人物转向
        if (InputDir != Vector3.zero)
        {
            Quaternion targetRotation = Quaternion.LookRotation(InputDir);
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, Time.deltaTime * 12f);
        }
    }//以相机方向为准
    public void CheckGrounded()
    {
        RaycastHit hit;
        if (Physics.Raycast(transform.position + new Vector3(0, stepOffset, 0), Vector3.down, out hit, 2000f, rayCastMask))
        {
            GroundNormal = hit.normal;
            float feetPosition = transform.position.y - (Height / 2f);

            if (transform.position.y >= hit.point.y && (feetPosition - hit.point.y) <= skin)
            {
                IsGrounded = true;
            }
            else
            {
                IsGrounded = false;
            }
        }
    }
    public void SnapToGround()
    {
        if (!IsGrounded) return;
        if (Physics.Raycast(transform.position + new Vector3(0, stepOffset, 0), Vector3.down, out RaycastHit hit, 2000f, rayCastMask))
        {
            transform.position = new Vector3(transform.position.x, hit.point.y + Height / 2f, transform.position.z);
        }
    }
    private void PreventWallPenetration()
    {
        if (Velocity.magnitude < 0.001f) return;

        float dt = Time.fixedDeltaTime;
        //天花板检测
        if (Velocity.y > 0)
        {
            Vector3 headSphereCenter = transform.position + Vector3.up * (Height / 2f - Radius);
            float checkDist = Velocity.y * dt + skin;
            Collider[] overlaps = Physics.OverlapSphere(headSphereCenter, Radius, rayCastMask);
            if (overlaps.Length > 0)
            {
                Velocity.y = 0;
            }
        }
        Vector3 moveDir = Velocity.normalized;
        float totalCheckDist = Velocity.magnitude * dt + skin;
        if (Physics.SphereCast(transform.position, Radius * 0.9f, moveDir, out RaycastHit wallHit, totalCheckDist, rayCastMask))
        {
            Velocity = Vector3.ProjectOnPlane(Velocity, wallHit.normal);
        }
    }
    public bool CheckWall(out RaycastHit wallHit)
    {
        // 空中向移动方向或角色正前方检测墙体
        Vector3 checkDir = InputDir != Vector3.zero ? InputDir : transform.forward;
        float checkDist = Radius+0.5f; // 检测半径 + 容错
        
        
        return Physics.Raycast(transform.position, checkDir, out wallHit, checkDist, wallMask);
    }
}
