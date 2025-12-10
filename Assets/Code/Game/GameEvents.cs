using System;

public static class GameEvents
{
    public static Action OnShoot;
    public static Action OnHit;

    public static Action<float> OnChangeSpeedProjectline;
}