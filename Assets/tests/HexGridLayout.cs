using UnityEngine;

public class HexGridLayout : MonoBehaviour
{
    [Header("Grid Settings")]
    public Vector2Int gridSize;


    [Header("Title Settings")]
    public float outerSize = 1f;
    public float innerSize = 0f;
    public float height = 1f;
    public bool isFlatTopped;
    public Material material;

    private void OnEnable()
    {
        LayoutGrid();
    }
    public void OnValidate()
    {
        if (Application.isPlaying)
        {
            LayoutGrid();
        }
    }

    private void LayoutGrid()
    {
        if (Application.isEditor && !Application.isPlaying)
        {
            for (int i = transform.childCount - 1; i >= 0; i--)
                DestroyImmediate(transform.GetChild(i).gameObject);
        }
        else
        {
            for (int i = transform.childCount - 1; i >= 0; i--)
                Destroy(transform.GetChild(i).gameObject);
        }

        // fallback material
        if (material == null)
        {
            Shader shader = Shader.Find("Standard");
            material = new Material(shader);
        }

        // ensure sensible inner size
        if (innerSize <= 0f) innerSize = outerSize * Mathf.Cos(30f * Mathf.Deg2Rad);




        for (int y = 0; y < gridSize.y; y++)
        {
            for(int x = 0; x < gridSize.x; x++)
            {
                GameObject tile = new GameObject($"Hex {x},{y}", typeof(HexRender));
                tile.transform.position = GetPositionForHexFromCoordinate(new Vector2Int(x, y));

                HexRender hexRender = tile.GetComponent<HexRender>();
                hexRender.isFlatTopped = isFlatTopped;
                hexRender.height = height;
                hexRender.innerSize = innerSize;
                hexRender.outerSize = outerSize;
                hexRender.SetMaterial(material);
                hexRender.DrawMesh();

                tile.transform.SetParent(transform, true);
            }
        }
    }

    public Vector3 GetPositionForHexFromCoordinate(Vector2Int coordinate)
    {
        int column = coordinate.x;
        int row = coordinate.y;
        float widht;
        float height;
        float xPossition;
        float yPossition;
        bool shouldOffset;
        float horizontalDistance;
        float verticalDistance;
        float offset;
        float size =  outerSize;

        if (!isFlatTopped)
        {
            shouldOffset = (row % 2) == 0;
            widht = Mathf.Sqrt(3) * size;
            height = 2f * size;

            horizontalDistance = widht;
            verticalDistance = height * (3f / 4f);
            offset = (shouldOffset) ? widht / 2 : 0;

            xPossition = (column * (horizontalDistance)) + offset;
            yPossition = (row * (verticalDistance));
        }
        else
        {
            shouldOffset = (column % 2) == 0;
            widht = 2f * size;
            height = Mathf.Sqrt(3) * size;

            horizontalDistance = widht * (3f/4f);
            verticalDistance = height;

            offset = (shouldOffset) ? height / 2 : 0;
            xPossition = (column * (horizontalDistance));
            yPossition = (row * (verticalDistance)) - offset;
        }
        return new Vector3(xPossition, 0, -yPossition);
    }
}
