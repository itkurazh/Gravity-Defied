using NaughtyAttributes;
using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class Character : Entity
{
    [BoxGroup("References"), SerializeField] private Transform _root;
    [BoxGroup("References"), SerializeField] private Transform _cameraPivot;
    
    private CharacterController _characterController;

    private Vector3 _rRoot;
    private Vector3 _rCamera;
    
    private Vector3 _velocity;
    
    private PlayerConfig _config => Configs.Get<PlayerConfig>();

    override protected void Awake()
    {
        base.Awake();
        
        _characterController = GetComponent<CharacterController>();
    }
    
    protected override void Subscribe()
    {
        
    }

    protected override void Unsubscribe()
    {
        
    }

    protected virtual void MoveTo(Vector3 direction)
    {
        if(direction == Vector3.zero)
            return;
        
        var speed = GetSpeed(direction.magnitude);
        var normalized = direction.normalized;
        var inverse = _root.TransformDirection(normalized);
        var velocity = inverse * speed;
        
        _velocity = Vector3.Lerp(_velocity, velocity, 15 * Time.deltaTime);
        
        _characterController.Move(velocity * Time.deltaTime);
    }

    protected virtual void Rotate(Vector3 axis)
    {
        _rRoot.y += axis.y * _config.Sensitivity;
        Quaternion rRoot = Quaternion.Euler(_rRoot);
        _root.rotation = rRoot;
        
        _rCamera.x -= axis.x * _config.Sensitivity;
        _rCamera.x = Mathf.Clamp(_rCamera.x, _config.MinCameraAngle, _config.MaxCameraAngle);
        Quaternion rCamera = Quaternion.Euler(_rCamera);
        _cameraPivot.localRotation = rCamera;
    }

    private float GetSpeed(float t)
    {
        var result = _config.Acceleration.Evaluate(t) * _config.Speed;

        return result;
    }
}