using UnityEngine;

public class CameraController: MonoBehaviour
{
    [Header("追踪目标")]
    public Transform target;           
    public Vector3 targetOffset = new Vector3(0, 1.5f, 0); 
    [Header("视角参数")]
    public float distance = 5.0f;      
    public float sensitivityX = 3.0f;   
    public float sensitivityY = 2.0f;   
    public float minPitch = -20f;       
    public float maxPitch = 80f;      

    [Header("相机防穿墙")]
    public LayerMask obstacleMask;    
    public float cameraRadius = 0.2f;  

    private float m_currentX = 0.0f;
    private float m_currentY = 0.0f;

    private void Start()
    {
        // 锁定并隐藏鼠标指针
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        Vector3 angles = transform.eulerAngles;
        m_currentX = angles.y;
        m_currentY = angles.x;
    }

    private void LateUpdate()
    {
        if (!target) return;

        // 1. 获取鼠标输入
        m_currentX += Input.GetAxis("Mouse X") * sensitivityX;
        m_currentY -= Input.GetAxis("Mouse Y") * sensitivityY;

        // 2. 限制垂直俯仰角度，防止翻转
        m_currentY = Mathf.Clamp(m_currentY, minPitch, maxPitch);

        // 3. 计算旋转与目标点位置
        Quaternion rotation = Quaternion.Euler(m_currentY, m_currentX, 0);
        Vector3 focusPoint = target.position + targetOffset;
        Vector3 desiredCameraPos = focusPoint - (rotation * Vector3.forward * distance);

        // 4. 相机防穿墙检测：如果目标与相机之间有障碍物，将相机前移
        float currentDistance = distance;
        Vector3 castDirection = (desiredCameraPos - focusPoint).normalized;

        if (Physics.SphereCast(focusPoint, cameraRadius, castDirection, out RaycastHit hit, distance, obstacleMask))
        {
            currentDistance = Mathf.Clamp(hit.distance, 0.5f, distance);
        }

        // 5. 应用最终位置与旋转
        transform.position = focusPoint - (rotation * Vector3.forward * currentDistance);
        transform.LookAt(focusPoint);
    }
}