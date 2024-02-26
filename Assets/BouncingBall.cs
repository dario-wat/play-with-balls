using UnityEngine;

public class BouncingBall : MonoBehaviour
{

    public float speed = 5f;
    public float angle = 0;    // In radians

    private float width;
    private float height;

    void Start()
    {
        Camera mainCamera = Camera.main;

        if (mainCamera != null)
        {
            float cameraHeight = mainCamera.orthographicSize * 2f;
            float cameraWidth = cameraHeight * mainCamera.aspect;
            this.width = cameraWidth;
            this.height = cameraHeight;

            Debug.Log("Scene Width: " + cameraWidth);
            Debug.Log("Scene Height: " + cameraHeight);
        }
        else
        {
            Debug.LogError("Main camera not found!");
        }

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
        if ((transform.position.x > this.width / 2 || transform.position.x < -this.width / 2))
        {
            frameCount = 0;
            this.angle = Mathf.PI - this.angle;

            this.UpdateVelocity();
        }
        else if (transform.position.y > this.height / 2 || transform.position.y < -this.height / 2)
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