using NaughtyAttributes;
using UnityEngine;

public abstract class Weapon : Entity, IWeapon
{
    [BoxGroup("References"), SerializeField] protected Transform SpawnBullet;
    
    public virtual void Shoot()
    {
        
    }
}