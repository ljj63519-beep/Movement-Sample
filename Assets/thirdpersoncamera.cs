using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class thirdpersoncamera : MonoBehaviour
{
    public Transform Target;
    [SerializeField] float m_freeMoveRadius;//移动半径
    public Vector3 m_focusPoint;//相机位置
    [SerializeField] Vector3 targetpoint;
    private Vector3 offset;
    [SerializeField] float m_focusCentering;//平滑系数
    float distance;
    float t;
    [Header("视角参数")]
    public float sensitivityX = 3.0f;
    public float sensitivityY = 2.0f;
    public float minPitch = -20f;
    public float maxPitch = 80f;
    private void Start()
    {
        m_focusPoint= Target.position;
        targetpoint = Target.position;
        offset= m_focusPoint - this.transform.position;
    }
    private void Update()
    {
        targetpoint = Target.position;
        float distance=Vector3.Distance(targetpoint, m_focusPoint);
        if (distance > 0.01f && m_focusCentering > 0)
        {
            t = Mathf.Pow(1 - m_focusCentering, Time.deltaTime);
        }
        if(distance >= m_freeMoveRadius)
        {
            t = Mathf.Min(t, m_freeMoveRadius / distance);
            m_focusPoint= Vector3.Lerp(targetpoint,m_focusPoint,t);
            this.transform.position = m_focusPoint - offset;
        }
    }
}
