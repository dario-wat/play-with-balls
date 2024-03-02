using UnityEngine;

public class DynamicGridGenerator : MonoBehaviour
{
  public GameObject squarePrefab;
  public int gridWidth = 10;
  public int gridHeight = 10;
  public float cellSize = 1f;
  public float gap = 0.1f;

  void Start()
  {
    GenerateGrid();
  }

  private void GenerateGrid()
  {
    GenerateSubGrid(0, gridWidth / 2, 0, gridHeight / 2, ColorGroups.GetColor(ColorGroup.Blue));
    GenerateSubGrid(0, gridWidth / 2, gridHeight / 2, gridHeight, ColorGroups.GetColor(ColorGroup.Green));
    GenerateSubGrid(gridWidth / 2, gridWidth, 0, gridHeight / 2, ColorGroups.GetColor(ColorGroup.Red));
    GenerateSubGrid(gridWidth / 2, gridWidth, gridHeight / 2, gridHeight, ColorGroups.GetColor(ColorGroup.Yellow));
  }

  // Generates a square grid for a single color
  private void GenerateSubGrid(int startX, int endX, int startY, int endY, Color color)
  {
    for (int x = startX; x < endX; x++)
    {
      for (int y = startY; y < endY; y++)
      {
        Vector3 position = new Vector3(x * (cellSize + gap), y * (cellSize + gap), 0) + transform.position;
        var child = Instantiate(squarePrefab, position, Quaternion.identity);
        child.transform.SetParent(transform);
        child.transform.localScale = new Vector3(cellSize, cellSize, 1.0f);

        SpriteRenderer spriteRenderer = child.GetComponent<SpriteRenderer>();
        spriteRenderer.color = color;
      }
    }
  }
}
