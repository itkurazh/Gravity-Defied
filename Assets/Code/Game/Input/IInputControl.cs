using UnityEngine;

public interface IInputControl
{
    bool Move(out Vector3 direction);
    bool Rotate(out Vector3 axis);
    bool Fire();
}