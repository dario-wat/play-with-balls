using UnityEngine;

public class TextureGridScript : MonoBehaviour
{
  public int rows = 10;
  public int columns = 10;
  public int squareSize = 20; // In pixels

  private Texture2D gridTexture;
  private SpriteRenderer spriteRenderer;
  private BoxCollider2D boxCollider;

  void Start()
  {
    CreateGrid();
  }

  void CreateGrid()
  {
    // Initialize the Texture2D with transparency
    gridTexture = new Texture2D(columns * squareSize, rows * squareSize, TextureFormat.RGBA32, false);

    // Loop to fill the initial grid with transparent pixels
    Color[] transparentPixels = new Color[columns * squareSize * rows * squareSize];
    for (int i = 0; i < transparentPixels.Length; i++)
    {
      transparentPixels[i] = Color.clear;
    }
    gridTexture.SetPixels(transparentPixels);

    // Loop to fill each quadrant with a specific color
    FillQuadrant(0, 0, columns / 2, rows / 2, Color.red); // Top-left quadrant
    FillQuadrant(columns / 2, 0, columns / 2, rows / 2, Color.green); // Top-right quadrant
    FillQuadrant(0, rows / 2, columns / 2, rows / 2, Color.blue); // Bottom-left quadrant
    FillQuadrant(columns / 2, rows / 2, columns / 2, rows / 2, Color.yellow); // Bottom-right quadrant

    // Apply changes to the texture
    gridTexture.Apply();

    // Convert the Texture2D to a Sprite
    Sprite sprite = Sprite.Create(gridTexture, new Rect(0, 0, gridTexture.width, gridTexture.height), new Vector2(0.5f, 0.5f));

    // Create a GameObject with a SpriteRenderer and a BoxCollider2D
    // GameObject gridObject = new GameObject("Grid");
    spriteRenderer = gameObject.AddComponent<SpriteRenderer>();
    spriteRenderer.sprite = sprite;
    spriteRenderer.sortingOrder = 1; // Adjust sorting order
    boxCollider = gameObject.AddComponent<BoxCollider2D>();
    boxCollider.isTrigger = true;
  }



  void FillSquare(int startX, int startY, int width, int height, Color color)
  {
    for (int x = startX; x < startX + width; x++)
    {
      for (int y = startY; y < startY + height; y++)
      {
        gridTexture.SetPixel(x, y, color);
      }
    }
  }

  void FillSquareByGridCoord(Vector2Int coord)
  {
    FillSquare(coord.x * squareSize, coord.y * squareSize, squareSize, squareSize, Color.red);
  }

  void FillQuadrant(int startX, int startY, int width, int height, Color color)
  {
    for (int x = startX; x < startX + width; x++)
    {
      for (int y = startY; y < startY + height; y++)
      {
        FillSquare(x * squareSize, y * squareSize, squareSize, squareSize, color);
      }
    }
  }

  void OnTriggerEnter2D(Collider2D other)
  {


    Vector2 circlePosition = other.gameObject.transform.position;
    Vector2Int gridCoord = GetGridCoordFromGlobalPosition(circlePosition);


    // Debug.Log(gridCoord)

    BouncingBall ball = other.gameObject.GetComponent<BouncingBall>();
    // Debug.Log(ball.Color() + " " + GetColorAtCoord(gridCoord));
    if (ball.Color() == GetColorAtCoord(gridCoord))
    {
      return;
    }


    FillSquareByGridCoord(gridCoord);
    gridTexture.Apply();
    Destroy(other.gameObject);
  }

  void OnTriggerStay2D(Collider2D other)
  {


    Vector2 circlePosition = other.gameObject.transform.position;
    Vector2Int gridCoord = GetGridCoordFromGlobalPosition(circlePosition);

    BouncingBall ball = other.gameObject.GetComponent<BouncingBall>();
    if (ball.Color() == GetColorAtCoord(gridCoord))
    {
      return;
    }

    // Debug.Log(gridCoord)
    // BouncingBall ball = other.gameObject.GetComponent<BouncingBall>();
    FillSquareByGridCoord(gridCoord);
    gridTexture.Apply();
    Destroy(other.gameObject);
  }

  // Finds the (x,y) coordinate in the grid for a given global position.
  // This will return something even if the point is outside of the grid.
  // TODO should probably fix the above.
  private Vector2Int GetGridCoordFromGlobalPosition(Vector2 globalPosition)
  {
    Vector2 localPosition = transform.InverseTransformPoint(globalPosition);

    Bounds bounds = boxCollider.bounds;
    Vector2 localMin = transform.InverseTransformPoint(bounds.min);
    Vector2 localMax = transform.InverseTransformPoint(bounds.max);

    float minX = localMin.x;
    float maxX = localMax.x;
    float minY = localMin.y;
    float maxY = localMax.y;

    int x = Mathf.FloorToInt(((localPosition.x - minX) / (maxX - minX)) * columns);
    int y = Mathf.FloorToInt(((localPosition.y - minY) / (maxY - minY)) * rows);

    int clampedX = Mathf.Clamp(x, 0, columns - 1);
    int clampedY = Mathf.Clamp(y, 0, rows - 1);

    return new Vector2Int(clampedX, clampedY);
  }

  private Color GetColorAtCoord(Vector2Int coord)
  {
    // Debug.Log(coord.x * squareSize + squareSize / 2 + " " + coord.y * squareSize + squareSize / 2);
    return gridTexture.GetPixel(
      coord.x * squareSize + squareSize / 2,
      coord.y * squareSize + squareSize / 2
    );
  }
}
