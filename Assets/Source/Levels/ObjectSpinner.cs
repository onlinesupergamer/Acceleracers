using UnityEngine;

public class ObjectSpinner : MonoBehaviour
{

    public float SpinSpeed;
    public Vector3 SpinDirection;


    void Start()
    {
        
    }

    
    void Update()
    {

        transform.Rotate(SpinDirection, SpinSpeed * Time.deltaTime, Space.Self);

    }
}
