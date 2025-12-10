using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public static class WeaponUtils
{
    public static Vector3[] GetTrajectory(Vector3 origin, Vector3 speed)
    {
        List<Vector3> points = new List<Vector3>();

        for(int i = 0; i < 100; i++)
        {
            float time = i * 0.1f;

            var result = origin + speed * time + Physics.gravity * time * time / 2f;

            if(result.y >= -1)
            {
                if(points.Count > 1)
                {
                    if (HasCollision(points[points.Count - 2], result, out CollisionInfo collisionInfo))
                    {
                        points.Add(collisionInfo.hitPosition);
                        break;
                    }
                    else
                    {
                        points.Add(result);
                    }
                }
                else
                {
                    points.Add(result);
                }
            }
            else
                break;
        }
        
        return points.ToArray();
    }
    
    public static Vector3[] GetTrajectoryWithCollision(Vector3 origin, Vector3 speed)
    {
        List<Vector3> points = new List<Vector3>();

        for(int i = 0; i < 100; i++)
        {
            float time = i * 0.1f;

            var result = origin + speed * time + Physics.gravity * time * time / 2f;

            if(result.y >= -1)
            {
                if(points.Count > 1)
                {
                    if (HasCollision(points[points.Count - 2], result, out CollisionInfo collisionInfo))
                    {
                        points.Add(collisionInfo.hitPosition);
                        
                         var reflectPoints = GetTrajectory(collisionInfo.hitPosition, collisionInfo.reflect * (speed.magnitude / 2f));
                         points.AddRange(reflectPoints);
                        break;
                    }
                    else
                    {
                        points.Add(result);
                    }
                }
                else
                {
                    points.Add(result);
                }
            }
            else
                break;
        }
        
        return points.ToArray();
    }

    private static bool HasCollision(Vector3 from, Vector3 to, out CollisionInfo collisionInfo)
    {
        collisionInfo = new CollisionInfo();
        
        Vector3 direction = (to - from);
        bool result = Physics.Raycast(from, direction, out RaycastHit hit, direction.magnitude);
        
        if(result)
        {
            collisionInfo.reflect = Vector3.Reflect(direction, hit.normal);
            collisionInfo.hitPosition = hit.point;
        }
        
        return result;
    }
}

public struct CollisionInfo
{
    public Vector3 reflect;
    public Vector3 hitPosition;
}