using System.Linq;
using UnityEngine;

[RequireComponent(typeof(MeshFilter), typeof(MeshRenderer))]
public class ProjectlineRenderer : MonoBehaviour
{
    [SerializeField] private int _xSize, _ySize;

    private Vector3[] _vertices;
    private int[] _triangles;
    private Mesh _mesh;

    private void Start()
    {
        Generate();
    }

    void Update()
    {
        //Generate();
        Sine(Time.timeSinceLevelLoad);
        AssignMesh();
    }

    void Sine(float time)
    {
        Vector3 origin = new Vector3(_xSize / 2f, _ySize / 2f, 0f);
        
        for (int i = 0; i < _vertices.Length; i++)
        {
            Vector3 vertex = _vertices[i];
            float dist = (vertex - origin).magnitude;
            vertex.z = Mathf.Sin(time + dist);
            _vertices[i] = vertex;
        }
    }

    void AssignMesh()
    {
        //_mesh.Clear();
        _mesh.vertices = _vertices.ToArray();
        _mesh.triangles = _mesh.triangles;
    }

    private void Generate()
    {
        _mesh = new Mesh();
        GetComponent<MeshFilter>().mesh = _mesh;
        _mesh.name = "Plane";

        _vertices = new Vector3[(_xSize + 1) * (_ySize + 1)];
        Vector2[] uvs = new Vector2[_vertices.Length];
        Vector4[] tangents = new Vector4[_vertices.Length];
        Vector4 tangent = new Vector4(1f, 0f, 0f, -1f);
        for (int i = 0, y = 0; y <= _ySize; y++)
        {
            for (int x = 0; x <= _xSize; x++, i++)
            {
                _vertices[i] = new Vector3(x, y);
                _vertices[i].z = Mathf.Sin(Random.Range(1, 5) * _vertices[i].x);
                uvs[i] = new Vector2((float)x / _xSize, (float)y / _ySize);
                tangents[i] = tangent;
            }
        }
        _mesh.vertices = _vertices;
        _mesh.uv = uvs;
        _mesh.tangents = tangents;

        _triangles = new int[_xSize * _ySize * 6];
        int ti = 0, vi = 0;
        for (int y = 0; y < _ySize; y++, vi++)
        {
            for (int x = 0; x < _xSize; x++, ti += 6, vi++)
            {
                _triangles[ti] = vi;
                _triangles[ti + 1] = _triangles[ti + 4] = vi + _xSize + 1;
                _triangles[ti + 2] = _triangles[ti + 3] = vi + 1;
                _triangles[ti + 5] = vi + _xSize + 2;
            }
        }
                

        _mesh.triangles = _triangles;
        _mesh.RecalculateNormals();
    }
}
