using UnityEngine;

public class BouncingBall : MonoBehaviour
{

  public float speed = 5f;

  void Start()
  {
    // Set initial velocity
    GetComponent<Rigidbody2D>().velocity = transform.up * speed;

    // Invoke("DestroyGameObject", 10f);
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
    return GetComponent<SpriteRenderer>().color;
  }
}