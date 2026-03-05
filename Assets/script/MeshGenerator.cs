using UnityEngine;

[RequireComponent(typeof(MeshFilter), typeof(MeshRenderer))]
public class MeshGenerator : MonoBehaviour
{
    [Header("Skill Values")]
    public float attack = 50f;
    public float speed = 50f;
    public float health = 50f;
    public float defense = 50f;
    public float mana = 50f;
    public float strength = 50f;

    [Header("Settings")]
    public Material mat;
    public float scaleFactor = 0.02f;
    public string sortingLayerName = "Default";
    public int sortingOrder = 10;

    private Mesh mesh;

    private void OnValidate()
    {
        GenerateMesh();
    }

    private void Start()
    {
        GenerateMesh();
    }

    private void GenerateMesh()
    {
        if (mesh == null)
        {
            mesh = new Mesh();
            mesh.name = "SkillMesh";
            GetComponent<MeshFilter>().mesh = mesh;
        }

        MeshRenderer rend = GetComponent<MeshRenderer>();
        rend.material = mat;
        rend.sortingLayerName = sortingLayerName;
        rend.sortingOrder = sortingOrder;
        float[] values = { attack, speed, health, defense, mana, strength };
        Vector3[] vertices = new Vector3[6];
        float angleStep = (2 * Mathf.PI) / 6;

        for (int i = 0; i < 6; i++)
        {
            float angle = -i * angleStep + Mathf.PI / 2;
            float r = values[i] * scaleFactor;
            vertices[i] = new Vector3(r * Mathf.Cos(angle), r * Mathf.Sin(angle), 0);
        }
        mesh.vertices = vertices;

        int[] triangles = new int[12];
        for (int i = 0; i < 4; i++)
        {
            triangles[i * 3] = 0;
            triangles[i * 3 + 1] = i + 1;
            triangles[i * 3 + 2] = i + 2;
        }

        mesh.triangles = triangles;
        mesh.RecalculateNormals();
    }
}