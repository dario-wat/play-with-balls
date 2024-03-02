using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Turret : MonoBehaviour
{
  public ColorGroup colorGroup;
  public float rotationSpeed = 1f;
  // TODO this needs to be improved
  public float shootingInterval = 0.6f;
  public float rotationAngle = 90f;
  public GameObject projectilePrefab;
  public Transform shootPoint;

  private float rotated = 0f;
  private float rotationDirection = 1.0f;

  void Start()
  {
    InvokeRepeating("Shoot", 0f, shootingInterval);
  }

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
    ShootSingle(Quaternion.Euler(0f, 0f, 5f) * shootPoint.rotation);
    ShootSingle(shootPoint.rotation);
    ShootSingle(Quaternion.Euler(0f, 0f, -5f) * shootPoint.rotation);
  }

  private void ShootSingle(Quaternion rotation)
  {
    GameObject newProjectile = Instantiate(projectilePrefab, shootPoint.position, rotation);
    newProjectile.SetActive(true);

    Ball projectileScript = newProjectile.GetComponent<Ball>();
    projectileScript.colorGroup = colorGroup;
  }
}
