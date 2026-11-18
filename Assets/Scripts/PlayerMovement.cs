using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

[RequireComponent(typeof(Rigidbody))]
public class PlayerMovement : MonoBehaviour
{
    public LayerMask rayCastMask;
    private Vector3 m_inputDir;
    private float m_height;
    private float m_radius;
    [SerializeField] private bool m_isGrounded;
    public float m_speedModify;
    private Vector3 m_velocity;
    public float m_jumpSpeedModify;
    private Vector3 m_groundNormal;
    [Header("步长和皮肤容错")]
    [SerializeField] private float stepOffset;
    [SerializeField] private float skin;
    private void Start()
    {
        m_height = GetComponent<CapsuleCollider>().height;
        m_radius = GetComponent<CapsuleCollider>().radius;
        m_speedModify = m_speedModify > 0 ? m_speedModify : 50;
    }
    private void Update()
    {
        Debug.DrawRay(transform.position,m_groundNormal*10  ,Color.red);
        Debug.DrawRay(transform.position, m_velocity,Color.black);
    }
    void FixedUpdate()
    {
        float x = Input.GetAxis("Horizontal");
        float z = Input.GetAxis("Vertical");
        float jump= Input.GetButton("Jump") ? 1 : 0;
        m_inputDir.x = x;
        m_inputDir.z = z;
        m_inputDir.y = 0;
        if (m_isGrounded)
        {
            m_velocity = ProjectOnPlane(m_inputDir,m_groundNormal);
            m_velocity= m_velocity.normalized *m_speedModify*Time.fixedDeltaTime;
            if (jump > 0)
            {
                m_velocity.y = jump * m_jumpSpeedModify * Time.fixedDeltaTime;
            }
        }
        else
        {
            m_velocity += Physics.gravity * Time.deltaTime;
        }
        //detect the wall
        RaycastHit raycasthit;
        if (Physics.Raycast(transform.position,m_velocity,out raycasthit, m_velocity.magnitude * Time.fixedDeltaTime+m_radius+skin))
        {
            m_velocity=Vector3.ProjectOnPlane(m_velocity,raycasthit.normal);
        }
        //lock on the ground
        if(Physics.Raycast(transform.position+new Vector3(0, stepOffset, 0),Vector3.down,out raycasthit, 2000, rayCastMask)){
           m_groundNormal = raycasthit.normal;//法向量
            if(transform.position.y >= raycasthit.point.y && transform.position.y-(
                
                raycasthit.point.y + m_height / 2)<=skin)
            {
                m_isGrounded = true;
                transform.position = new Vector3(transform.position.x, raycasthit.point.y + m_height / 2, transform.position.z);
            }
            else
            {
                m_isGrounded = false;
            }
            if (m_velocity.y > 0)
            {
                m_isGrounded = false;
            }
        }
        gameObject.transform.position += m_velocity * Time.deltaTime;
    }
    private Vector3 ProjectOnPlane(Vector3 velocity,Vector3 normal)
    {
        float dot=Vector3.Dot(velocity, normal);
        Vector3 target = velocity - dot*normal;
        return target;
    }
}
