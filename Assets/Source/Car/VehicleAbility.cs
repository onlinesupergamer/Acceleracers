using UnityEngine;

public class VehicleAbility : MonoBehaviour
{
    public bool bIsToggle = false;
    public bool bIsActive = false;

    void Start()
    {
        
    }


    void Update() 
    {

    }

    void FixedUpdate()
    {
        
    }

    public virtual void ActivateAbility() 
    {
        bIsActive = true;
    }

    public virtual void DeactivateAbility()
    {
        bIsActive = false;
        
    }

    public virtual void UseAbilitySingle()
    {
        
    }

    
}
