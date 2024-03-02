using UnityEngine;

public class SquareScript : MonoBehaviour
{

  void Start()
  {
  }

  void Update()
  {
    // Debug.Log(gameObject.name);
  }

  void OnCollisionEnter2D(Collision2D collision)
  {
    SpriteRenderer spriteRenderer = GetComponent<SpriteRenderer>();
    // spriteRenderer.color = Colors.squareColors[Random.Range(0, Colors.squareColors.Length)];

    var ballSprite = collision.gameObject.GetComponent<SpriteRenderer>();
    if (ballSprite.color == spriteRenderer.color)
    {
      return;
    }
    spriteRenderer.color = ballSprite.color;

    Destroy(collision.gameObject);
  }
}