using UnityEngine;

[CreateAssetMenu(menuName = AssetDefineConstants.CONFIGS + "LauncherConfig", fileName = "LauncherConfig")]
public class LauncherConfig : Config
{
    [Min(1)] public float MinSpeed;
    [Min(1)] public float MaxSpeed;
}