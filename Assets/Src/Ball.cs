using UnityEngine;

public class Ball : MonoBehaviour {

  public ColorGroup colorGroup;
  public float speed = 5f;
  public int power = 2;
  // TODO bounds shold be inferred from the grid
  public Bounds bounds;

  // TODO
  // public Transform ballContainer;

  private Rigidbody2D rigidBody;
  private SpriteRenderer spriteRenderer;

  private const int DIRECTION_CHANGE_LIMIT = 10;
  private int horizontalChange = 0;
  private int verticalChange = 0;

  void Start() {
    // Set initial velocity
    rigidBody = GetComponent<Rigidbody2D>();
    rigidBody.velocity = transform.up * speed;

    // Set ball color
    spriteRenderer = GetComponent<SpriteRenderer>();
    spriteRenderer.color = ColorGroups.GetColor(colorGroup);

    // transform.parent = ballContainer;
  }

  void Update() {
    horizontalChange--;
    verticalChange--;
    // TODO this currently uses manual physics because it's a lot more performant.
    // It can handle >10k balls compared to physics handling about 4k.
    // In the future I might wanna also disable physics for the grid as well.
    // TODO set bounds from texture 2d
    Vector2? normal = null;
    bool canChangeHorizontal = horizontalChange < 0;
    bool canChangeVertical = verticalChange < 0;
    float r = spriteRenderer.size.x / 2;
    // TODO account for ball size
    if (canChangeHorizontal && transform.position.x < bounds.min.x + r) {
      normal = new Vector2(-1f, 0f);
      horizontalChange = DIRECTION_CHANGE_LIMIT;
    } else if (canChangeHorizontal && transform.position.x > bounds.max.x - r) {
      normal = new Vector2(1f, 0f);
      horizontalChange = DIRECTION_CHANGE_LIMIT;
    } else if (canChangeVertical && transform.position.y < bounds.min.y + r) {
      normal = new Vector2(0f, -1f);
      verticalChange = DIRECTION_CHANGE_LIMIT;
    } else if (canChangeVertical && transform.position.y > bounds.max.y - r) {
      normal = new Vector2(0f, 1f);
      verticalChange = DIRECTION_CHANGE_LIMIT;
    }

    if (normal.HasValue) {
      Vector2 reflection = Vector2.Reflect(rigidBody.velocity, normal.Value);
      rigidBody.velocity = reflection;
    }
  }

  public void ReducePower() {
    power -= 1;
    if (power <= 0) {
      Destroy(gameObject);
    }
  }
}