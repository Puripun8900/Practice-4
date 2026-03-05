using UnityEngine;
using System.Collections.Generic;

[System.Serializable]
public class SkillData
{
    public string skillName; 
    public float power; 
}

[RequireComponent(typeof(MeshFilter), typeof(MeshRenderer))]
public class MenuSkill : MonoBehaviour
{
    [Header("Skill Configuration")]
    public List<SkillData> skills = new List<SkillData>();
    
    [Header("Settings")]
    public Material mat;
    public Color meshColor = new Color(0, 1, 0, 0.5f); 
    public float scaleFactor = 0.02f;
    public string sortingLayerName = "Default";
    public int sortingOrder = 10;

    private Mesh mesh;

    private void Update()
    {
        GenerateMesh();
    }

    private void Start()
    {
        GenerateMesh();
    }

    private void GenerateMesh()
    {
        if (skills.Count < 3) return;

        if (mesh == null)
        {
            mesh = new Mesh();
            mesh.name = "DynamicSkillMesh";
            GetComponent<MeshFilter>().mesh = mesh;
        }

        MeshRenderer rend = GetComponent<MeshRenderer>();
        rend.material = mat;
        
        rend.material.color = meshColor; 

        rend.sortingLayerName = sortingLayerName;
        rend.sortingOrder = sortingOrder;

        int sideCount = skills.Count;
        Vector3[] vertices = new Vector3[sideCount];
        float angleStep = (2 * Mathf.PI) / sideCount;

        for (int i = 0; i < sideCount; i++)
        {
            float angle = -i * angleStep + Mathf.PI / 2;
            float r = skills[i].power * scaleFactor;
            vertices[i] = new Vector3(r * Mathf.Cos(angle), r * Mathf.Sin(angle), 0);
        }
        mesh.vertices = vertices;

        int triangleCount = sideCount - 2;
        int[] triangles = new int[triangleCount * 3];

        for (int i = 0; i < triangleCount; i++)
        {
            triangles[i * 3] = 0;
            triangles[i * 3 + 1] = i + 1;
            triangles[i * 3 + 2] = i + 2;
        }

        mesh.triangles = triangles;
        mesh.RecalculateNormals();
        mesh.RecalculateBounds();
    }
}