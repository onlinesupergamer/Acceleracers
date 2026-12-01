using UnityEngine;
using UnityEngine.UI;

public class CarHUD : MonoBehaviour
{
    public VehicleComponent TargetCar;
    public TMPro.TextMeshProUGUI SpeedText;
    public Slider BoostBar;


    void Start()
    {

    }


    void Update()
    {
        UpdateSpeed();
        UpdateBoost();
    }

    void UpdateSpeed() 
    {
        int m_CurrentSpeed = (int)Remap(TargetCar.GetCurrentSpeed(), 0.0f, 130.0f, 0.0f, 300.0f);
        m_CurrentSpeed = Mathf.Clamp(m_CurrentSpeed, 0, 300);
        SpeedText.text = m_CurrentSpeed.ToString() + " MPH";
        
    }

    void UpdateBoost() 
    {
        BoostBar.value = TargetCar.CurrentBoostAmount;
    }

    public float Remap(float value, float from1, float to1, float from2, float to2)
    {
        return (value - from1) / (to1 - from1) * (to2 - from2) + from2;
    }

}
