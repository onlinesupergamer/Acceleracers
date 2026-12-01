using UnityEngine;

public class JumpJetsAbility : VehicleAbility
{
    // Plans to have it either do a short hop over an obstacle, or hover off the ground just slightly

    public float HopForce;
    public float HoverDistance;
    public Rigidbody CarRb;


    // Only Hop if car is grounded. To Hover, press the ability button again while in the air
    public bool bIsGrounded;


    public override void UseAbilitySingle() 
    {
        //print("Activated Jump Jets!");
        JumpJetsHop();
    }

    void JumpJetsHop() 
    {
        CarRb.AddForce(Vector3.up * HopForce, ForceMode.Impulse);
    }
}
