using UnityEngine;

public class BouncingBall : MonoBehaviour
{

  public float speed = 5f;
  public float angle = 0;    // In radians

  private Screen screen;

  void Start()
  {
    this.screen = Screen.Instance;
    // Set initial velocity
    this.UpdateVelocity();
  }

  int frameCount = 0;

  void Update()
  {
    frameCount++;
    if (frameCount < 20)
    {
      return;
    }

    // Bounce off walls
    if ((transform.position.x > this.screen.width / 2 || transform.position.x < -this.screen.width / 2))
    {
      frameCount = 0;
      this.angle = Mathf.PI - this.angle;

      this.UpdateVelocity();
    }
    else if (transform.position.y > this.screen.height / 2 || transform.position.y < -this.screen.height / 2)
    {
      frameCount = 0;
      this.angle = -this.angle;

      this.UpdateVelocity();
    }
  }

  private void UpdateVelocity()
  {
    GetComponent<Rigidbody2D>().velocity = new Vector2(
        this.speed * Mathf.Cos(this.angle),
        this.speed * Mathf.Sin(this.angle)
    );
  }
}