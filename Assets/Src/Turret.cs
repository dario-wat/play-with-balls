using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Turret : MonoBehaviour
{
  public float rotationSpeed = 1f;
  public float shootingInterval = 0.6f;
  public GameObject projectilePrefab;
  public Transform shootPoint;

  public float rotationAngle = 90f;
  private float rotated = 0f;
  private float rotationDirection = 1.0f;

  // Start is called before the first frame update
  void Start()
  {
    InvokeRepeating("Shoot", 0f, shootingInterval);
  }

  // Update is called once per frame
  void Update()
  {
    var toRotate = rotationDirection * rotationSpeed * Time.deltaTime;
    transform.Rotate(Vector3.forward, toRotate);
    rotated += toRotate;

    if (rotated < 0f)
    {
      rotationDirection = 1.0f;
    }
    else if (rotated >= rotationAngle)
    {
      rotationDirection = -1.0f;
    }
  }

  void Shoot()
  {
    Quaternion leftRotation = Quaternion.Euler(0f, 0f, 5f) * shootPoint.rotation;
    Quaternion rightRotation = Quaternion.Euler(0f, 0f, -5f) * shootPoint.rotation;

    GameObject newProjectile = Instantiate(projectilePrefab, shootPoint.position, shootPoint.rotation);
    newProjectile.SetActive(true);
    var spriteRenderer = newProjectile.GetComponent<SpriteRenderer>();
    spriteRenderer.color = Color.red;

    GameObject newProjectile2 = Instantiate(projectilePrefab, shootPoint.position, leftRotation);
    newProjectile2.SetActive(true);
    var spriteRenderer2 = newProjectile2.GetComponent<SpriteRenderer>();
    spriteRenderer2.color = Color.red;

    GameObject newProjectile3 = Instantiate(projectilePrefab, shootPoint.position, rightRotation);
    newProjectile3.SetActive(true);
    var spriteRenderer3 = newProjectile3.GetComponent<SpriteRenderer>();
    spriteRenderer3.color = Color.red;
  }
}
