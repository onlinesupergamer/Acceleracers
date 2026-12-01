using UnityEngine;

public class WheelComponent : MonoBehaviour
{
    public Rigidbody CarRb;
    public VehicleComponent Car;
    public GameObject WheelModel;
    public float WheelStiffness;
    public float WheelDamper;
    public float WheelMaxDistance;
    public float WheelRestDistance;
    public float WheelRadius;
    public RaycastHit WheelHit;
    public LayerMask GroundLayer;
    public bool bIsTurningWheel = false;
    public bool bIsPoweredWheel = false;
    public float TireGrip;
    public AnimationCurve GripCurve;


    [HideInInspector] public bool bIsGrounded = false;

    [SerializeField] bool bIsInvertedWheel;

    float m_CurrentDistance;
    float m_PrevDistance;
    float m_Force;



    void Start()
    {

    }

    void Update()
    {
        WheelAnimation();

    }


    void FixedUpdate()
    {
        WheelSuspension();
    }

    void WheelSuspension()
    {
        Vector3 m_Start = transform.position;
        Vector3 m_End = -transform.up;

        if (Physics.Raycast(m_Start, m_End, out WheelHit, WheelMaxDistance, GroundLayer))
        {
            m_CurrentDistance = WheelHit.distance;
            float m_Velocity = (m_PrevDistance - m_CurrentDistance) / Time.deltaTime;
            m_Force = WheelStiffness * (WheelRestDistance - m_CurrentDistance) + WheelDamper * m_Velocity;
            CarRb.AddForceAtPosition(WheelHit.normal * m_Force, WheelHit.point);
            m_PrevDistance = m_CurrentDistance;
            bIsGrounded = true;

            WheelFriction();
        }

        else
        {
            m_PrevDistance = WheelRestDistance;
            bIsGrounded = false;
        }

        Debug.DrawLine(m_Start, m_Start + (m_End * WheelMaxDistance), Color.green, 0.0f);

    }

    void WheelFriction() 
    {
        Vector3 m_TireVelocity = CarRb.GetPointVelocity(transform.position);
        float m_SidewaysSpeed = Vector3.Dot(m_TireVelocity, transform.right);
        float m_GripFactor = Mathf.Abs(m_SidewaysSpeed / m_TireVelocity.magnitude);
        float m_Traction = GripCurve.Evaluate(m_GripFactor);

        if (Car.bIsHandbrake) 
        {
            m_Traction = 0.1f;
        }

        CarRb.AddForceAtPosition(-transform.right * m_SidewaysSpeed * TireGrip * m_Traction, transform.position + (-transform.up * (m_CurrentDistance / 2)));
    }

    void WheelAnimation() 
    {
        Vector3 m_Position = Vector3.zero;

        if (bIsGrounded)
        {
            m_Position.y = -m_CurrentDistance + WheelRadius;

        }

        else 
        {
            float m_Cache = -WheelMaxDistance + WheelRadius;
            m_Position.y = m_Cache;
        }

        WheelModel.transform.localPosition = m_Position;


        if (bIsPoweredWheel && Car.bIsHandbrake)
            return;


        float m_WheelRotation = Vector3.Dot(CarRb.linearVelocity, transform.forward) / WheelRadius;
        float m_Angle = m_WheelRotation * Time.deltaTime;
        Vector3 m_Rot = WheelModel.transform.localRotation.eulerAngles;

        int m_WheelDirection = bIsInvertedWheel ? -1 : 1;

        WheelModel.transform.Rotate(new Vector3((m_Angle * 25.0f ) * m_WheelDirection, 0, 0), Space.Self);
        

    }
}
