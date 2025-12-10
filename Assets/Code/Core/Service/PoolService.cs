using System.Collections.Generic;
using UnityEngine;

public interface IPoolService
{
    void CreatePool(GameObject reference, int size);
    
    GameObject Get(GameObject reference);
    
    void Free(GameObject reference);
}

public class PoolService : MonoBehaviour, IPoolService
{
    public static IPoolService Instance { get; private set; }
    
    private Dictionary<GameObject, Pool> _pools = new Dictionary<GameObject, Pool>();
    
    private void Awake()
    {
        Instance = this;
    }
    
    public void CreatePool(GameObject reference, int size)
    {
        GameObject root = new GameObject($"Pool[{reference.name}]");
        
        Pool pool = new Pool(root.transform, reference, size);
        
        _pools.Add(reference, pool);
    }

    public GameObject Get(GameObject reference)
    {
        GameObject result = null;
        
        if (_pools.TryGetValue(reference, out var pool))
        {
            foreach (var item in pool.Objects)
                if(!item.activeSelf)
                {
                    result = item;
                    break;
                }
        }
        
        if(result)
        {
            result.SetActive(true);
            return result;
        }
        else
            throw new KeyNotFoundException($"Pool {reference.name} not found");
    }

    public void Free(GameObject reference)
    {
        reference.SetActive(false);
    }
}

public class Pool
{
    public GameObject Reference { get; private set; }
    
    public List<GameObject> Objects { get; private set; }
    
    public Pool(Transform root, GameObject reference, int size)
    {
        Reference = reference;
        Objects = new List<GameObject>();

        for (int i = 0; i < size; i++)
        {
            var poolObject = GameObject.Instantiate(Reference, root) as GameObject;
            poolObject.SetActive(false);
            Objects.Add(poolObject);
        }
    }
}