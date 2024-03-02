using UnityEngine;

public class Ball : MonoBehaviour
{

  public ColorGroup colorGroup;
  public float speed = 5f;
  public float splash = 2f;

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

  void Update()
  {
    // TODO this currently uses manual physics because it's a lot more performant.
    // It can handle >10k balls compared to physics handling about 4k.
    // In the future I might wanna also disable physics for the grid as well.
    // Screen screen = Screen.Instance;
    // Vector2? normal = null;
    // if (transform.position.x < -screen.width / 2)
    // {
    //   normal = new Vector2(-1f, 0f);
    // }
    // else if (transform.position.x > screen.width / 2)
    // {
    //   normal = new Vector2(1f, 0f);
    // }
    // else if (transform.position.y < -screen.height / 2)
    // {
    //   normal = new Vector2(0f, -1f);
    // }
    // else if (transform.position.y > screen.height / 2)
    // {
    //   normal = new Vector2(0f, 1f);
    // }

    // if (normal.HasValue)
    // {
    //   Vector2 reflection = Vector2.Reflect(rigidBody.velocity, normal.Value);
    //   rigidBody.velocity = reflection;
    // }
  }

  void OnCollisionEnter2D(Collision2D collision)
  {
    // Collisions between balls are ignored due to Layer setup

    // TODO this tends to be expensive, might be better to set bounds
    // using the grid and bounce the balls off that way
    // Reflect the ball off the collision surface
    if (collision.gameObject.layer == LayerMask.NameToLayer("Edges"))
    {
      Vector2 reflection = Vector2.Reflect(rigidBody.velocity, collision.contacts[0].normal);
      rigidBody.velocity = reflection;
    }
  }

  public void ReduceSplash()
  {
    splash -= 1f;
    if (splash <= 0f)
    {
      Destroy(gameObject);
    }
  }
}