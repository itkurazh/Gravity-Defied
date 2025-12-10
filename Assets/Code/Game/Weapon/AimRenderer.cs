using NaughtyAttributes;
using UnityEngine;

[RequireComponent(typeof(LineRenderer))]
public class AimRenderer : MonoBehaviour
{
    [BoxGroup("Property"), SerializeField] private float _srollSpeed = 3.4f;
    
    private LineRenderer _renderer;

    private Vector2 _offset;

    private void Awake()
    {
        _renderer = GetComponent<LineRenderer>();
    }

    private void Update()
    {
        _offset.x -= _srollSpeed * Time.deltaTime;

        if (_offset.x < -1)
            _offset.x += 1;
        
        _renderer.material.SetTextureOffset("_MainTex", _offset);
    }

    public void Draw(Vector3[] points)
    {
        _renderer.positionCount = points.Length;
        _renderer.SetPositions(points);
    }
}