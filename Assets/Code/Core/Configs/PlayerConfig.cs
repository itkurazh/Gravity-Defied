using NaughtyAttributes;
using UnityEngine;
using UnityEngine.Serialization;

[CreateAssetMenu(menuName = AssetDefineConstants.CONFIGS + "PlayerConfig", fileName = "PlayerConfig")]
public class PlayerConfig : Config
{ 
    [BoxGroup("Locomotion"), Range(0, 50)] public float Speed;
    [BoxGroup("Locomotion")] public AnimationCurve Acceleration;
    
    [BoxGroup("Camera")] public float MinCameraAngle;
    [BoxGroup("Camera")] public float MaxCameraAngle;
    [BoxGroup("Camera"), Min(1)] public float Sensitivity;
}