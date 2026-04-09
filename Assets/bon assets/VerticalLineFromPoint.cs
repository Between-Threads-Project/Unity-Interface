using UnityEngine;

public class VerticalLinesFromPoints : MonoBehaviour
{
    public Transform point1;
    public Transform point2;
    public Transform point3;
    public Transform point4;

    public float length = 1.0f;

    public Material lineMaterial;

    private LineRenderer line1;
    private LineRenderer line2;
    private LineRenderer line3;
    private LineRenderer line4;


    void Start()
    {
        line1 = CreateLine("Line1");
        line2 = CreateLine("Line2");
        line3 = CreateLine("Line3");
        line4 = CreateLine("Line4");

    }

    LineRenderer CreateLine(string name)
    {
        GameObject obj = new GameObject(name);
        obj.transform.parent = transform;

        LineRenderer lr = obj.AddComponent<LineRenderer>();
        lr.positionCount = 2;
        lr.startWidth = 0.1f;
        lr.endWidth = 0.1f;

        lr.material = new Material(Shader.Find("Unlit/Color"));
        lr.material.color = Color.green;    

        if (lineMaterial != null)
            lr.material = lineMaterial; // <-- assigne le matériau ici

        return lr;
    }

    void Update()
    {
        UpdateLine(line1, point1);
        UpdateLine(line2, point2);
        UpdateLine(line3, point3);
        UpdateLine(line4, point4);
    }

    void UpdateLine(LineRenderer line, Transform point)
    {
        if (point == null) return;

        Vector3 start = point.position;
        Vector3 end = start + Vector3.down * length;

        line.SetPosition(0, start);
        line.SetPosition(1, end);
    }
}