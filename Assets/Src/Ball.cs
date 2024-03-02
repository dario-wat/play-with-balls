using UnityEngine;

public class Ball : MonoBehaviour
{

  public ColorGroup colorGroup;
  public float speed = 5f;

  private Rigidbody2D rigidBody;
  private SpriteRenderer spriteRenderer;

  void Start()
  {
    // Set initial velocity
    rigidBody = GetComponent<Rigidbody2D>();
    rigidBody.velocity = transform.up * speed;

    // Set ball color
    spriteRenderer = GetComponent<SpriteRenderer>();
    spriteRenderer.color = ColorGroups.GetColor(colorGroup);
  }

  void Update() { }

  void OnCollisionEnter2D(Collision2D collision)
  {
    // Ignore collisions between balls
    // TODO maybe remove now that there are layers
    if (collision.gameObject.layer == LayerMask.NameToLayer("Ball"))
    {
      return;
    }

    // DestroyGameObject();

    // Reflect the ball off the collision surface
    if (collision.gameObject.layer == LayerMask.NameToLayer("Edges"))
    {
      Rigidbody2D rigidBody = GetComponent<Rigidbody2D>();
      Vector2 reflection = Vector2.Reflect(rigidBody.velocity, collision.contacts[0].normal);
      rigidBody.velocity = reflection;
    }
  }

  void DestroyGameObject()
  {
    Destroy(gameObject);
  }

  public Color Color()
  {
    return spriteRenderer.color;
  }
}