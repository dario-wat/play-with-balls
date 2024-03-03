using Unity.VisualScripting;
using UnityEngine;

public class TextureGridScript : MonoBehaviour {
  public int rows = 10;
  public int columns = 10;
  public int squareSize = 20; // In pixels

  private ColorGroup[,] colorGrid;

  // Memoize
  // private Vector2Int[,]

  private Texture2D gridTexture;
  private SpriteRenderer spriteRenderer;
  private BoxCollider2D boxCollider;

  void Start() {
    CreateColorGrid();
    CreateTextureGrid();

    Sprite sprite = Sprite.Create(
      gridTexture,
      new Rect(0, 0, gridTexture.width, gridTexture.height),
      new Vector2(0.5f, 0.5f)
    );

    spriteRenderer = gameObject.AddComponent<SpriteRenderer>();
    spriteRenderer.sprite = sprite;
    spriteRenderer.sortingOrder = 0;

    // TODO remove box collider
    boxCollider = gameObject.AddComponent<BoxCollider2D>();
    boxCollider.isTrigger = true;
  }

  void Update() {
    Ball[] balls = GameObject.FindObjectsOfType<Ball>();
    foreach (var obj in balls) {
      HandleCollision(obj);
    }

    // TODO instead of setting pixels for each ball, maybe it's more
    // performant to simply convert color grid to texture on each update
    gridTexture.Apply();
  }

  // Creates a 2D array with ColorGroup for each cell in the grid
  private void CreateColorGrid() {
    colorGrid = new ColorGroup[rows, columns];
    FillColorGridArea(0, 0, columns / 2, rows / 2, ColorGroup.Blue);
    FillColorGridArea(columns / 2, 0, columns / 2, rows / 2, ColorGroup.Green);
    FillColorGridArea(0, rows / 2, columns / 2, rows / 2, ColorGroup.Red);
    FillColorGridArea(columns / 2, rows / 2, columns / 2, rows / 2, ColorGroup.Yellow);
  }

  // Helper function to fill out various quadrants of the color grid
  private void FillColorGridArea(
    int startX,
    int startY,
    int width,
    int height,
    ColorGroup colorGroup
  ) {
    for (int x = startX; x < startX + width; x++) {
      for (int y = startY; y < startY + height; y++) {
        colorGrid[x, y] = colorGroup;
      }
    }
  }

  // Initializes the texture grid by creating a Texture2D and applying
  // colors to pixels according to the color grid.
  private void CreateTextureGrid() {
    // Initialize the Texture2D with transparency
    gridTexture = new Texture2D(
      columns * squareSize,
      rows * squareSize,
      TextureFormat.RGBA32,
      false
    );

    Color[] transparentPixels = new Color[columns * squareSize * rows * squareSize];
    for (int i = 0; i < transparentPixels.Length; i++) {
      transparentPixels[i] = Color.clear;
    }
    gridTexture.SetPixels(transparentPixels);

    // Fill the texture grid from the color grid
    for (int x = 0; x < columns; x++) {
      for (int y = 0; y < rows; y++) {
        FillTextureGridArea(
          x * squareSize,
          y * squareSize,
          squareSize,
          squareSize,
          ColorGroups.GetColor(colorGrid[x, y])
        );
      }
    }
    gridTexture.Apply();
  }

  // Fills the texture grid area with a specific color
  private void FillTextureGridArea(int startX, int startY, int width, int height, Color color) {
    for (int x = startX; x < startX + width; x++) {
      for (int y = startY; y < startY + height; y++) {
        gridTexture.SetPixel(x, y, color);
      }
    }
  }

  // void OnTriggerEnter2D(Collider2D other)
  // {
  //   HandleCollision(other);
  // }

  // void OnTriggerStay2D(Collider2D other)
  // {
  //   HandleCollision(other);
  // }

  // Handles the collision between a ball and the grid. Updates the colors
  // accordingly and destroys the ball if necessary.
  private void HandleCollision(Ball ball) {
    Vector2 circlePosition = ball.transform.position;
    Vector2Int gridCoord = GetGridCoordFromGlobalPosition(circlePosition);
    int centerX = gridCoord.x;
    int centerY = gridCoord.y;


    // TODO predict where the ball is going to hit and exit early
    // TODO manually check for whether a ball is within bounds instead
    // of doing this whole trigger thing which is probably too slow
    // Ball ball = other.gameObject.GetComponent<Ball>();
    // if (ball == null
    //  || ball.colorGroup == colorGrid[centerX, centerY]
    // ) {
    //   return;
    // }
    // UpdateCell(centerX, centerY, ball.colorGroup);
    // Destroy(ball.gameObject);

    float radius = ball.splash;
    bool shouldReduce = false;

    for (int x = centerX - (int)radius; x <= centerX + (int)radius; x++) {
      for (int y = centerY - (int)radius; y <= centerY + (int)radius; y++) {
        if (
          !IsCoordInBounds(x, y)
          || !IsWithinRadius(centerX, centerY, x, y, radius)
          || ball.colorGroup == colorGrid[x, y]
          ) {
          continue;
        }
        UpdateCell(x, y, ball.colorGroup);
        shouldReduce = true;
      }
    }
    if (shouldReduce) {
      ball.ReduceSplash();
    }
  }

  private static bool IsWithinRadius(int centerX, int centerY, int x, int y, float radius) {
    float distance = (float)Mathf.Sqrt(Mathf.Pow(x - centerX, 2) + Mathf.Pow(y - centerY, 2));
    return distance <= radius;
  }

  private bool IsCoordInBounds(int x, int y) {
    return x >= 0 && y >= 0 && x < columns && y < rows;
  }

  // Fills a specific cell of the texture grid
  private void UpdateCell(int x, int y, ColorGroup colorGroup) {
    colorGrid[x, y] = colorGroup;
    FillTextureGridArea(
      x * squareSize,
      y * squareSize,
      squareSize,
      squareSize,
      ColorGroups.GetColor(colorGroup)
    );
  }

  // Finds the (x,y) coordinate in the grid for a given global position.
  // This will return something even if the point is outside of the grid.
  // TODO should probably fix the above.
  private Vector2Int GetGridCoordFromGlobalPosition(Vector2 globalPosition) {
    Vector2 localPosition = transform.InverseTransformPoint(globalPosition);

    Bounds bounds = boxCollider.bounds;
    Vector2 localMin = transform.InverseTransformPoint(bounds.min);
    Vector2 localMax = transform.InverseTransformPoint(bounds.max);

    float minX = localMin.x;
    float maxX = localMax.x;
    float minY = localMin.y;
    float maxY = localMax.y;

    int x = Mathf.FloorToInt((localPosition.x - minX) / (maxX - minX) * columns);
    int y = Mathf.FloorToInt((localPosition.y - minY) / (maxY - minY) * rows);

    int clampedX = Mathf.Clamp(x, 0, columns - 1);
    int clampedY = Mathf.Clamp(y, 0, rows - 1);

    return new Vector2Int(clampedX, clampedY);
  }
}
