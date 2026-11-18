using Unity.VisualScripting;
using UnityEngine;
using static UnityEngine.GraphicsBuffer;

public class NewVersionCamera : MonoBehaviour
{
    [Header("相机对象")]
    public Transform Target;

    [Header("位移目标与距离")]
    [SerializeField] float m_freeMoveRadius;//移动半径
    public Vector3 m_focusPoint;//相机位置
    [SerializeField] Vector3 targetpoint;
    private Vector3 offset;
    [SerializeField] float m_focusCentering;//平滑系数
    Vector3 lookPosition;
    float t;

    [Header("旋转目标与距离")]
    private Vector3 targetOffset; // 视线焦点偏移（看向头部/胸部）
    public Vector2 m_orbitAngles = new Vector2(45f, 0f);
    public float autoRotateSpeed = 20.0f;                // 自动旋转速度
    private Vector2 rotationinput;
    [SerializeField, Range(0f, 90f)]
    private float alignSmoothRange;

    [Header("鼠标灵敏度")]
    [SerializeField, Range(0f, 1f)]
    public float sensitivityX = 0.5f;
    [SerializeField, Range(0f, 1f)]
    public float sensitivityY = 0.5f;
    [Header("自动环绕对齐控制")]
    [SerializeField, Min(0f)] private float m_alignDelay = 3f; // 停止操作鼠标后，多久开始自动对齐
    private float m_lastManualRotationTime; // 记录最后一次鼠标操作的真实时间
    private Vector3 m_previousFocusPoint;   // 记录上一帧的焦点位置，用于计算移动朝向
    [Header("鼠标最高最低俯仰角")]
    public float m_minVerticalAngle;                       // 最低俯角
    public float m_maxVerticalAngle;                      // 最高仰角
    [Header("相机剪裁")]
    private Camera m_regularCamera;
    public LayerMask rayCastMask;
    private Vector3 CameraHalfExtends
    {
        get
        {
            Vector3 halfExtends;
            halfExtends.y = m_regularCamera.nearClipPlane * Mathf.Tan(0.5f * Mathf.Deg2Rad * m_regularCamera.fieldOfView);
            halfExtends.x = halfExtends.y * m_regularCamera.aspect;
            halfExtends.z = 0f;
            return halfExtends;
        }
    }

    private void Start()
    {
        m_regularCamera = GetComponent<Camera>();
        // 抓取当前相机的初始角度
        Vector3 euler = transform.eulerAngles;
        m_orbitAngles.x = euler.y; // 左右偏转
        m_orbitAngles.y = euler.x; // 上下偏转 
        //初始位置
        offset = this.transform.position - Target.transform.position;
        // 开启鼠标控制
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
        m_previousFocusPoint = m_focusPoint;
    }

    private void LateUpdate()
    {
        if (!Target) return;
        //
        //
        //记录上一帧的焦点位置
        m_previousFocusPoint = m_focusPoint;
        //平移
        targetpoint = Target.position;
        float distance = Vector3.Distance(targetpoint, m_focusPoint);
        if (distance > 0.01f && m_focusCentering > 0)
        {
            t = Mathf.Pow(1 - m_focusCentering, Time.deltaTime);
        }
        if (distance >= m_freeMoveRadius)
        {
            t = Mathf.Min(t, m_freeMoveRadius / distance);
            m_focusPoint = Vector3.Lerp(targetpoint, m_focusPoint, t);
        }
        //旋转
        if (ManualRotation() || AutomaticRotation())
        {
            constrainingAngles(); // 角度限制
        }
        Quaternion lookRotation = Quaternion.Euler(m_orbitAngles.y, m_orbitAngles.x, 0);//绕x轴方向旋转，绕y轴方向旋转
        Vector3 lookDirection = lookRotation * Vector3.forward;//世界坐标系下的分量
        lookPosition = m_focusPoint - lookDirection * offset.magnitude;

        //碰撞检测
        Vector3 rectOffset = lookDirection * m_regularCamera.nearClipPlane;//相机和显示平面之间的距离
        Vector3 rectPosition = lookPosition + rectOffset;//实际投射的地方
        Vector3 castFrom = m_focusPoint;
        Vector3 castLine = rectPosition - castFrom;//从物体开始发射线
        float castDistance = castLine.magnitude;//线的长度
        Vector3 castDirection = castLine / castDistance;//线的方向

        if (Physics.BoxCast(
            castFrom, CameraHalfExtends, castDirection, out RaycastHit hit, lookRotation, castDistance, rayCastMask))
        {
            rectPosition = castFrom + castDirection * hit.distance;//成像位置
            lookPosition = rectPosition - rectOffset;//实际相机位置

        }
        transform.SetPositionAndRotation(lookPosition, lookRotation);
    }
    private void constrainingAngles()
    {
        m_orbitAngles.y = Mathf.Clamp(m_orbitAngles.y, m_minVerticalAngle, m_maxVerticalAngle);
        if (m_orbitAngles.x > 360f || m_orbitAngles.x < -360f)
        {
            m_orbitAngles.x %= 360f;
        }
    }
     private bool ManualRotation()
     {
         // 获取鼠标输入
         float inputX = Input.GetAxis("Mouse X") * sensitivityX;
         float inputY = Input.GetAxis("Mouse Y") * sensitivityY;

         // 设置一个极小值阈值，忽略微小的鼠标漂移
         const float e = 0.001f;
         if (inputX < -e || inputX > e || inputY < -e || inputY > e)
         {
             // 更新旋转角度
             m_orbitAngles.x += inputX * Time.unscaledDeltaTime * autoRotateSpeed;
             m_orbitAngles.y -= inputY * Time.unscaledDeltaTime * autoRotateSpeed;

             // 记录最后一次操作的时间
             m_lastManualRotationTime = Time.unscaledTime;
             return true;
         }

         return false;
     }
    
      private bool AutomaticRotation()
     {
         // 检查是否还在手动操作的冷却延迟期内
         if (Time.unscaledTime - m_lastManualRotationTime < m_alignDelay)
         {
             return false;
         }

         // 计算焦点在 XZ 平面上的移动向量
         Vector2 movement = new Vector2(
             m_focusPoint.x - m_previousFocusPoint.x,
             m_focusPoint.z - m_previousFocusPoint.z
         );

         float movementDeltaSqr = movement.sqrMagnitude;
         // 如果移动量太小，认为角色静止，不需要自动旋转
         if (movementDeltaSqr < 0.0001f)
         {
             return false;
         }

         // 计算移动方向的朝向角 (Heading Angle)
         Vector2 direction = movement.normalized;
         float headingAngle = Mathf.Acos(direction.y) * Mathf.Rad2Deg;
         headingAngle = direction.x < 0f ? 360f - headingAngle : headingAngle;

         // 计算平滑旋转步长 (基于设定的速度和移动量)
         float rotationChange = autoRotateSpeed * Time.unscaledDeltaTime;

         // 可选：利用你已经定义的 alignSmoothRange 进行缓冲减速，避免对齐瞬间过于生硬
         float deltaAbs = Mathf.Abs(Mathf.DeltaAngle(m_orbitAngles.x, headingAngle));
         if (deltaAbs < alignSmoothRange)
         {
             rotationChange *= deltaAbs / alignSmoothRange;
         }
         else if (180f - deltaAbs < alignSmoothRange)
         {
             rotationChange *= (180f - deltaAbs) / alignSmoothRange;
         }

         // 向目标角度平滑移动
         m_orbitAngles.x = Mathf.MoveTowardsAngle(m_orbitAngles.x, headingAngle, rotationChange);
         return true;
     }
}