using System.Collections;
using NaughtyAttributes;
using UnityEngine;

public class CameraController : Entity
{
    [BoxGroup("Property"), SerializeField] private float _duration;
    [BoxGroup("Property"), SerializeField] private float _magnitude;
    
    [BoxGroup("References"), SerializeField] private Transform _shakeHolder;
    
    protected override void Subscribe()
    {
        GameEvents.OnHit += AddShake;
    }

    protected override void Unsubscribe()
    {
        GameEvents.OnHit -= AddShake;
    }

    private void AddShake()
    {
        StartCoroutine(DOShake());
        
        IEnumerator DOShake()
        {
            Vector3 position = _shakeHolder.localPosition;
            float time = 0f;

            while (time  < _duration)
            {
                Vector3 additive = new Vector3(GetMagnitude(), GetMagnitude(), GetMagnitude());
                
                _shakeHolder.localPosition = Vector3.Lerp(position, additive, 15f * Time.deltaTime);
                
                time += Time.deltaTime;
                
                yield return null;
            }
        }
        
        float GetMagnitude()
        {
            return Random.Range(-1f, 1f) * _magnitude;
        }
    }
}
