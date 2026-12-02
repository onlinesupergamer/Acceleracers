using Unity.Mathematics;
using UnityEditor;
using UnityEngine;

public class CarCamera : MonoBehaviour
{
    [Header("Camera Settings")]

    public Transform CarTarget;
    public Camera m_CarCamera;
    public Vector3 CameraPositionOffset;
    public Vector3 CameraLookOffset;
    public float RotationSpeed;
    public float ShakeFreq;
    public float ShakeAmp;
    public float MinFollowSpeed;
    public float MaxFollowSpeed;
    public float DefaultFOV;
    public float BoostFOV;
    public VehicleComponent m_Car;

    [Header("Camera Movement")]

    public float DistanceFollowSpeed;
    public float SideFollowSpeed;
    public float HeightFollowSpeed;

    public float PitchSpeed;
    public float RollSpeed;
    public float YawSpeed;


    [Header("Camera Debug")]

    public float RotateAngle = 0.0f;



    void Start()
    {
        ResetCamera();
    }

    
    void FixedUpdate()
    {
        MoveCamera();
        CameraFOV();

    }

    void MoveCamera() 
    {
        float m_SpeedRatio = m_Car.GetCurrentSpeed() / m_Car.TopSpeed;
        float m_ShakeMulti = m_Car.bIsBoosting ? 2.0f : 1.0f;

        float m_ShakeY = Mathf.Sin(Time.time * ShakeFreq) * ShakeAmp * m_ShakeMulti;
        float m_ShakeX = Mathf.Cos(Time.time * ShakeFreq * 1.1f) * ShakeAmp * m_ShakeMulti;

        float m_Speed = Mathf.Clamp(m_SpeedRatio, MinFollowSpeed, MaxFollowSpeed);
        Vector3 m_CurrentDirection = m_Car.CarRb.linearVelocity;
        Vector3 m_InversedDirection = CarTarget.position + (m_CurrentDirection * -1.0f);

        //Debug.DrawLine(CarTarget.transform.position, CarTarget.transform.position + (m_CurrentDirection * -m_CurrentDirection.magnitude), Color.green, 0.0f);



        if (m_Car.bIsGrounded)
        {
            Quaternion m_Rotation = Quaternion.LookRotation(CarTarget.position - transform.position, CarTarget.up) * Quaternion.Euler(CameraLookOffset);
            transform.rotation = Quaternion.Slerp(transform.rotation, m_Rotation, Time.deltaTime * RotationSpeed);
        }

        else 
        {
            Quaternion m_Rotation = Quaternion.LookRotation(CarTarget.position - transform.position, Vector3.up) * Quaternion.Euler(CameraLookOffset);
            transform.rotation = Quaternion.Slerp(transform.rotation, m_Rotation, Time.deltaTime * RotationSpeed);

        }

        Vector3 m_LocalPos = CarTarget.transform.InverseTransformPoint(transform.position);
        float x = Mathf.Lerp(m_LocalPos.x, CameraPositionOffset.x, Time.deltaTime * SideFollowSpeed * m_Speed);
        float y = Mathf.Lerp(m_LocalPos.y, CameraPositionOffset.y, Time.deltaTime * HeightFollowSpeed * m_Speed);
        float z = Mathf.Lerp(m_LocalPos.z, CameraPositionOffset.z, Time.deltaTime * DistanceFollowSpeed * m_Speed);

        Vector3 m_NewPosition = new Vector3(x + m_ShakeX * m_SpeedRatio, y + m_ShakeY * m_SpeedRatio, z);

        transform.position = CarTarget.transform.TransformPoint(m_NewPosition);
    }

    void CameraFOV() 
    {
        float m_SpeedRatio = m_Car.GetCurrentSpeed() / m_Car.TopSpeed;

        if (m_Car.bIsBoosting && m_Car.bIsGrounded)
        {
            m_CarCamera.fieldOfView = Mathf.Lerp(m_CarCamera.fieldOfView, BoostFOV, Time.deltaTime * 6.0f);
        }

        else if (!m_Car.bIsBoosting && m_Car.bIsGrounded)
        {

            m_CarCamera.fieldOfView = Mathf.Lerp(m_CarCamera.fieldOfView, DefaultFOV, Time.deltaTime * 4.0f);

        }

        if (!m_Car.bIsGrounded) 
        {
            m_CarCamera.fieldOfView = Mathf.Lerp(m_CarCamera.fieldOfView, 40, Time.deltaTime * 0.5f);

        }
    }

    void ResetCamera() 
    {
        Vector3 m_DistanceOffset = CarTarget.forward * CameraPositionOffset.z;
        Vector3 m_HeightOffset = CarTarget.up * CameraPositionOffset.y;
        Vector3 m_TotalOffset = CarTarget.position + (m_DistanceOffset + m_HeightOffset);

        transform.position = m_TotalOffset;
        transform.rotation = CarTarget.rotation * Quaternion.Euler(CameraLookOffset);
    }


}
