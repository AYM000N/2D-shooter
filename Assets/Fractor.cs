using UnityEngine;

public class Fractal : MonoBehaviour
{
    [Range(1, 6)][SerializeField] int cycles = 4;   // number of fractal cycles
    [SerializeField] float size = 4f;                // size of the big center cube
    [SerializeField] Material material;              // drag PyramidMat here

    static readonly Vector3[] sides = { Vector3.right, Vector3.left, Vector3.forward, Vector3.back };

    int builtCycles = -1;
    float builtSize;

    void Update()
    {
        if (cycles != builtCycles || size != builtSize)
            Build();
    }

    void Build()
    {
        foreach (Transform child in transform)
            Destroy(child.gameObject);

        MakePyramid(Vector3.zero, size, 1);

        builtCycles = cycles;
        builtSize = size;
        Debug.Log("Fractal built with " + cycles + " cycles");
    }

    void MakePyramid(Vector3 basePos, float c, int level)
    {
        GameObject cube = GameObject.CreatePrimitive(PrimitiveType.Cube);
        cube.name = "Cube L" + level;
        cube.transform.SetParent(transform, false);
        cube.transform.localPosition = basePos + Vector3.up * c / 2f;
        cube.transform.localScale = Vector3.one * c;
        Destroy(cube.GetComponent<BoxCollider>());

        if (material != null)
            cube.GetComponent<Renderer>().sharedMaterial = material;   // use your material

        if (level >= cycles) return;

        float half = c / 2f;
        MakePyramid(basePos + Vector3.up * c, half, level + 1);      // small pyramid on top
        foreach (Vector3 dir in sides)
            MakePyramid(basePos + dir * half, half, level + 1);      // 4 small pyramids on the sides
    }
}