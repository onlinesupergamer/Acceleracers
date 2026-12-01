using UnityEngine;
using static Unity.U2D.Physics.PhysicsShape;

public class VehicleComponent : MonoBehaviour
{
    [Header("Car Physics/Settings")]

    public Rigidbody CarRb;
    public GameObject CarModel;
    public VehicleAbility CarAbility;
    public WheelComponent[] Wheels = new WheelComponent[4];
    public AnimationCurve EngineCurve;
    public AnimationCurve SteeringCurve;
    public float EngineForce;
    public float TopSpeed;
    public float MaxTurningAngle;
    public float VehicleGravity;
    public float CurrentBoostAmount = 100.0f;


    [Header("Effects")]

    public Color TireBoostColor;
    public Color m_CarBodyBoostColor;
    public float BoostFXBrightness = 10.0f;
    public GameObject SparkEffect;
    public TrailRenderer[] BoostTrails;
    public int WheelMaterialIndex;
    public int CarBodyMaterialIndex;
    public int BrakelightMaterialIndex;


    [HideInInspector] public bool bIsBoosting = false;
    [HideInInspector] public bool bIsHandbrake = false;
    [HideInInspector] public bool bAbilityActive = false;
    [HideInInspector] public bool bIsGrounded = false;


    VehicleInputActions m_VehicleActions;
    float m_AccelerationInput;
    float m_SteeringInput;
    float m_GravityFactor = 1.0f;
    float m_CurrentSteeringAngle = 0.0f;
    Vector2 m_StuntInput;

    Material m_BrakeLightMaterial;
    Material[] m_TireMaterial = new Material[4];
    Material m_CarBodyMaterial;


    void Awake()
    {
        m_VehicleActions = new VehicleInputActions();
        m_VehicleActions.Enable();
        m_BrakeLightMaterial = CarModel.GetComponent<Renderer>().materials[BrakelightMaterialIndex];
        m_CarBodyMaterial = CarModel.GetComponent<Renderer>().materials[CarBodyMaterialIndex];

        for (int i = 0; i < m_TireMaterial.Length; i++) 
        {
            m_TireMaterial[i] = Wheels[i].WheelModel.GetComponentInChildren<Renderer>().materials[WheelMaterialIndex];
        }
    }

    void OnDisable()
    {
        m_VehicleActions.Disable();
    }

    void Update()
    {
        GetInputs();

        if (Wheels[0].bIsGrounded || Wheels[1].bIsGrounded || Wheels[2].bIsGrounded || Wheels[3].bIsGrounded)
        {
            bIsGrounded = true;
            CarRb.angularDamping = 0.15f;
        }

        else 
        {
            bIsGrounded = false;
            CarRb.angularDamping = 0.05f;

        }

        BoostFX();


    }

    void FixedUpdate()
    {
        Drive();
        CalculateGravity();
        StuntRotation();


        if (bIsHandbrake && bIsGrounded)
        {
            // This doesn't seem to let forces act on the suspension

            CarRb.linearVelocity *= 0.992f;
            CarRb.angularVelocity *= 0.995f;

            //float m_CurrentVelocity = CarRb.linearVelocity.magnitude;
            //CarRb.AddForce(-CarRb.linearVelocity * m_CurrentVelocity * 6.0f);


            // ToDo: Maybe add a sort of drift assist here

            if (m_SteeringInput > 0) 
            {
                //print("Steering Right!");
                

            }

            if (m_SteeringInput < 0) 
            {
                //print("Steering Left!");
                

            }
        }
    }

    void GetInputs() 
    {
        m_AccelerationInput = m_VehicleActions.Drive.Accelerate.ReadValue<float>();
        m_SteeringInput = m_VehicleActions.Drive.Steer.ReadValue<float>();
        m_StuntInput[0] = m_VehicleActions.Drive.Steer.ReadValue<float>();
        m_StuntInput[1] = m_VehicleActions.Drive.Pitch.ReadValue<float>();
        bIsHandbrake = m_VehicleActions.Drive.HandBrake.IsPressed();



        if(m_VehicleActions.Drive.Ability.WasPressedThisFrame())
        {
            if(!CarAbility.bIsToggle)
            {
                CarAbility.UseAbilitySingle();
                
            }

            else
            {
                if(CarAbility.bIsActive)
                {
                    CarAbility.DeactivateAbility();
                    bAbilityActive = false;
                }

                else
                {
                    CarAbility.ActivateAbility();
                    bAbilityActive = true;
                }
            }

        }

        if (m_VehicleActions.Drive.Boost.IsPressed() && m_AccelerationInput > 0)
        {
            bIsBoosting = true;
        }

        else 
        {
            bIsBoosting = false;

        }
    }

    void Drive() 
    {
        float m_SpeedRatio = GetCurrentSpeed() / TopSpeed;
        float m_CurveForce = EngineCurve.Evaluate(m_SpeedRatio);
        float m_SteeringCurveAngle = SteeringCurve.Evaluate(m_SpeedRatio);
        float m_Angle = m_SteeringInput * MaxTurningAngle;
        m_CurrentSteeringAngle = Mathf.Lerp(m_CurrentSteeringAngle, m_SteeringCurveAngle * m_Angle, Time.deltaTime * 10.0f);


        foreach (WheelComponent m_Wheel in Wheels)
        {
            if (m_Wheel.bIsPoweredWheel)
            {
                if (m_Wheel.bIsGrounded)
                {
                    Vector3 m_Force = m_Wheel.transform.forward * (EngineForce * m_CurveForce) * m_AccelerationInput;
                    Vector3 m_ProjectedForce = m_Force - m_Wheel.WheelHit.normal * Vector3.Dot(m_Force, m_Wheel.WheelHit.normal);

                    if (bIsHandbrake)
                        return;

                    if (bIsBoosting)
                    {
                        CurrentBoostAmount -= 3.0f * Time.deltaTime;
                        CarRb.AddForceAtPosition(m_ProjectedForce * 1.5f, m_Wheel.WheelHit.point);
                    }

                    else 
                    {
                        CurrentBoostAmount += 2.5f * Time.deltaTime;
                        CarRb.AddForceAtPosition(m_Force, m_Wheel.WheelHit.point);

                    }

                    CurrentBoostAmount = Mathf.Clamp(CurrentBoostAmount, 0.0f, 100.0f);

                }
            }

            if (m_Wheel.bIsTurningWheel)
            {
                m_Wheel.transform.localRotation = Quaternion.Euler(new Vector3(0, m_CurrentSteeringAngle, 0));
            }
        }
    }

    void CalculateGravity() 
    {
        Vector3 m_GravityDirection = new Vector3(0, -1, 0);

        if (bIsGrounded)
        {
            m_GravityDirection = -transform.up;
            m_GravityFactor = 1.0f;

        }

        else 
        {
            m_GravityFactor += 4.5f * Time.deltaTime;

        }

        m_GravityFactor = Mathf.Clamp(m_GravityFactor, 1.0f, 8.0f);
        Vector3 m_GravityAmount = m_GravityDirection * m_GravityFactor;


        CarRb.AddForce(m_GravityAmount * VehicleGravity);


    }

    void BoostFX() 
    {
        // Ok, this is a mess here lmao

        if (m_AccelerationInput < 0  || bIsHandbrake)
        {
            m_BrakeLightMaterial.SetColor("_EmissionColor", new Color(1, 0, 0, 0) * 15.0f); // Should lerp over time to make it smooth
        }

        else
        {
            m_BrakeLightMaterial.SetColor("_EmissionColor", new Color(0, 0, 0, 0));

        }


        if (bIsBoosting)
        {
            m_CarBodyMaterial.SetColor("_EmissionColor", Color.Lerp(m_CarBodyMaterial.GetColor("_EmissionColor"), m_CarBodyBoostColor * BoostFXBrightness, Time.deltaTime * 8.0f));

        }

        else 
        {
            m_CarBodyMaterial.SetColor("_EmissionColor", Color.Lerp(m_CarBodyMaterial.GetColor("_EmissionColor"), new Color(0, 0, 0, 0), Time.deltaTime * 8.0f));

        }

        for (int i = 0; i < m_TireMaterial.Length; i++)
        {
            Color m_DefaultColor = new Color(0, 0, 0, 0);

                if (bIsBoosting)
                {
                    m_TireMaterial[i].SetColor("_EmissionColor", Color.Lerp(m_TireMaterial[i].GetColor("_EmissionColor"), TireBoostColor * BoostFXBrightness, Time.deltaTime * 8.0f));

                }

                else
                {
                    m_TireMaterial[i].SetColor("_EmissionColor", Color.Lerp(m_TireMaterial[i].GetColor("_EmissionColor"), m_DefaultColor, Time.deltaTime * 8.0f)); 

                }
         }

        for (int i = 0; i < BoostTrails.Length; i++) 
        {


            if (bIsBoosting && bIsGrounded)
            {
                BoostTrails[i].enabled = true;
            }

            else 
            {
                BoostTrails[i].enabled = false;

            }
        }

    }

    private void OnCollisionEnter(Collision collision)
    {
        HandleCollisions(collision);


    }

    private void OnCollisionStay(Collision collision)
    {
        HandleCollisions(collision);
    }

    void HandleCollisions(Collision collision) 
    {

        float m_UpwardsImpulse = Vector3.Dot(collision.contacts[0].impulse, CarRb.transform.up);
        CarRb.AddForceAtPosition(-transform.up * m_UpwardsImpulse, collision.contacts[0].point);

    }

    void StuntRotation() 
    {
        if (!bIsGrounded) 
        {
            CarRb.AddTorque((transform.right * 7.0f * m_StuntInput[1] + transform.up * m_StuntInput[0] * 7.0f) * Time.deltaTime, ForceMode.VelocityChange);

        }
    }

    public float GetCurrentSpeed() 
    {
        return Vector3.Dot(CarRb.linearVelocity, transform.forward);
    }
}
