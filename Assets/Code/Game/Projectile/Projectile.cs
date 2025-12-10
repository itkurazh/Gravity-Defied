using System;
using System.Collections;
using UnityEngine;

public class Projectile : MonoBehaviour
{
    public void Push(Vector3[] path, float speed, Action onCallback)
    {
        StartCoroutine(DOPush());
        
        IEnumerator DOPush()
        {
            int i = 1;
            
            while (i < path.Length)
            {
                transform.position = Vector3.MoveTowards(transform.position, path[i], speed * speed * Time.deltaTime);

                var dist = (path[i] - transform.position).sqrMagnitude;

                if (dist < 0.1f)
                    i++;
                
                yield return null;
            }
            
            onCallback?.Invoke();
        }
    }
}