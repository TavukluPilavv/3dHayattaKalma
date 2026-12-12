using UnityEngine;
[RequireComponent(typeof(MeshFilter))]
public class OceanWaveSurface : MonoBehaviour
{
    [SerializeField] float amplitude = 0.35f;
    [SerializeField] float frequency = 0.45f;
    Mesh mesh;
    Vector3[] baseVertices, vertices;
    void Start()
    {
        mesh = GetComponent<MeshFilter>().mesh;
        baseVertices = mesh.vertices;
        vertices = new Vector3[baseVertices.Length];
    }
    void Update()
    {
        if (!mesh) return;
        float t = Time.time * frequency;
        for (int i=0;i<vertices.Length;i++)
        {
            var v=baseVertices[i];
            v.y += (Mathf.Sin(v.x*0.07f+t)+Mathf.Cos(v.z*0.06f+t*1.2f))*amplitude;
            vertices[i]=v;
        }
        mesh.vertices=vertices;
        mesh.RecalculateNormals();
    }
}
