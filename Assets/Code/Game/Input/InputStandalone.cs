using UnityEngine;

public class InputStandalone : IInputControl
{
    public bool Move(out Vector3 direction)
    {
        direction  = Vector2.zero;
        
        direction.x = Input.GetAxis("Horizontal");
        direction.z = Input.GetAxis("Vertical");

        return direction.magnitude > 0;
    }

    public bool Rotate(out Vector3 axis)
    {
        axis = Vector2.zero;

        axis.x = Input.GetAxis("Mouse Y");
        axis.y = Input.GetAxis("Mouse X");
        
        return axis.magnitude > 0;
    }
    
    public bool Fire()
    {
        return Input.GetMouseButtonDown(0);
    }
}