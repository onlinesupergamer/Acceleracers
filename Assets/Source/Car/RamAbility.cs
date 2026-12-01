using UnityEngine;

public class RamAbility : VehicleAbility
{
    
    public GameObject Ram;
    public VehicleComponent Car;
    public Vector3 CastWidth;
    public float MaxDistance;
    public LayerMask DestructableLayer;
    public RaycastHit RayHit;


    public override void ActivateAbility() 
    {
        EnableRam();
    }

    public override void DeactivateAbility()
    {
        DisableRam();
    }

    void EnableRam()
    {
        Ram.SetActive(true);
        bIsActive = true;

    }

    void DisableRam()
    {
        Ram.SetActive(false);
        bIsActive = false;
        
    }


    void FixedUpdate()
    {
        if(bIsActive)
        {
            if(Physics.BoxCast(Ram.transform.position, CastWidth * 0.5f, Ram.transform.forward, out RayHit, Ram.transform.rotation, MaxDistance, DestructableLayer))
            {
                if(Car.GetCurrentSpeed() > 30.0f)
                {
                    Destroy(RayHit.collider.gameObject);
                }
                
                
            }
        }
    }

}
