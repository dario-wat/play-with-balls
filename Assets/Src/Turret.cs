using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Turret : MonoBehaviour
{
  public ColorGroup colorGroup;
  public float rotationSpeed = 1f;
  public float shootingInterval = 0.6f;
  public float rotationAngle = 90f;
  public Vector2Int shotCountRange = new Vector2Int(3, 5);
  public int angleSpread = 30;

  public GameObject projectilePrefab;
  public Transform shootPoint;
  public Transform ballContainer;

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
    int shots = Random.Range(shotCountRange.x, shotCountRange.y);
    for (int i = 0; i < shots; i++)
    {
      int angle = Random.Range(-angleSpread / 2, angleSpread / 2);
      ShootSingle(Quaternion.Euler(0f, 0f, angle) * shootPoint.rotation);
    }
  }

  private void ShootSingle(Quaternion rotation)
  {
    GameObject newProjectile = Instantiate(projectilePrefab, shootPoint.position, rotation);
    newProjectile.SetActive(true);

    Ball projectileScript = newProjectile.GetComponent<Ball>();
    projectileScript.colorGroup = colorGroup;

    newProjectile.transform.parent = ballContainer;
  }
}
