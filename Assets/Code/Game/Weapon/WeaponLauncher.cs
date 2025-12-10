using System.Collections;
using NaughtyAttributes;
using UnityEngine;

public class WeaponLauncher : Weapon
{
    private const string ANIMATOR_SHOOT = "Shoot";
    
    [BoxGroup("References"), SerializeField] private Animator _animator;
    [BoxGroup("References"), SerializeField] private AimRenderer _aimRenderer;
    [BoxGroup("References"), SerializeField] private Projectile _projectile;
    
    [BoxGroup("Effect"), SerializeField] private ParticleSystem _effectShoot;
    [BoxGroup("Effect"), SerializeField] private ParticleSystem _effectHit;
    [BoxGroup("Effect"), SerializeField] private GameObject _effectHitDecal;
    
    private LauncherConfig _config => Configs.Get<LauncherConfig>();

    private float _speed;

    private void Start()
    {
        Services.Pool.CreatePool(_projectile.gameObject, 10);
        Services.Pool.CreatePool(_effectHit.gameObject, 10);
        Services.Pool.CreatePool(_effectHitDecal.gameObject, 10);

        _speed = Configs.Get<LauncherConfig>().MinSpeed;
    }

    private void Update()
    {
        _aimRenderer.Draw(GetTrajectory());
    }

    protected override void Subscribe()
    {
        GameEvents.OnChangeSpeedProjectline += OnChangeSpeedProjectline;
    }

    override protected void Unsubscribe()
    {
        GameEvents.OnChangeSpeedProjectline -= OnChangeSpeedProjectline;
    }

    public override void Shoot()
    {
        base.Shoot();

        var trajectory = GetTrajectory();

        var projectile = GetProjectile();
        projectile.Push(trajectory, _speed, () =>
        {
            Services.Pool.Free(projectile.gameObject);
            
            Hit(trajectory[^1], trajectory[^2] - trajectory[^1]);
            
            GameEvents.OnHit?.Invoke();
        });
        
        _animator.SetTrigger(ANIMATOR_SHOOT);
        _effectShoot.Play();
        
        GameEvents.OnShoot?.Invoke();
    }

    private void Hit(Vector3 position, Vector3 direction)
    {
        var hit = Services.Pool.Get(_effectHit.gameObject);
        hit.transform.position = position;
        hit.transform.rotation = Quaternion.LookRotation(direction, Vector3.up);
        
        Physics.Raycast(position - direction.normalized * 3, direction * 100, out var hitRaycast);
        
        var hitDecal = Services.Pool.Get(_effectHitDecal.gameObject);
        hitDecal.transform.position = position;
        hitDecal.transform.forward = hitRaycast.normal;

        StartCoroutine(DOReturnToPool());
        
        IEnumerator DOReturnToPool()
        {
            yield return new WaitForSeconds(3f);
            
            Services.Pool.Free(hit.gameObject);
            Services.Pool.Free(hitDecal.gameObject);
            
        }
    }
        
    private Projectile GetProjectile()
    {
        var result = Services.Pool.Get(_projectile.gameObject).GetComponent<Projectile>();
        result.transform.position = SpawnBullet.position;
        result.transform.rotation = SpawnBullet.rotation;

        return result;
    }

    private Vector3[] GetTrajectory()
    {
        return WeaponUtils.GetTrajectoryWithCollision(SpawnBullet.position, SpawnBullet.forward * _speed);
    }

    private void OnChangeSpeedProjectline(float value)
    {
        _speed = value;
    }
}