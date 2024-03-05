using TMPro;
using UnityEngine;

public class Turret : MonoBehaviour {

  public ColorGroup colorGroup;
  public float rotationSpeed = 1f;
  public float shootingInterval = 0.6f;
  public float rotationAngle = 90f;
  public RangeInt shotCountRange = new(3, 5);
  public int angleSpread = 30;
  public int health = 1000;
  public int totalShots = 1000;

  public GameObject projectilePrefab;
  public Transform shootPoint;
  public TextMeshProUGUI healthText;

  private float rotated = 0f;
  private float rotationDirection = 1.0f;

  void Start() {
    InvokeRepeating(nameof(Shoot), 0f, shootingInterval);
  }

  void Update() {
    var toRotate = rotationDirection * rotationSpeed * Time.deltaTime;
    transform.Rotate(Vector3.forward, toRotate);
    rotated += toRotate;

    if (rotated < 0f) {
      rotationDirection = 1.0f;
    } else if (rotated >= rotationAngle) {
      rotationDirection = -1.0f;
    }

    // TODO this should be updated on shot taken
    // TODO it should also be health
    healthText.text = totalShots.ToString();
  }

  // TODO maybe use normal distribution
  private void Shoot() {
    int shots = Random.Range(shotCountRange.lo, shotCountRange.hi);
    shots = Mathf.Clamp(shots, 0, totalShots);
    for (int i = 0; i < shots; i++) {
      int angle = Random.Range(-angleSpread / 2, angleSpread / 2);
      ShootSingle(Quaternion.Euler(0f, 0f, angle) * shootPoint.rotation);
    }

    UpdateTotalShots(-shots);
  }

  public void UpdateTotalShots(int diff) {
    // TODO update total shots text
    totalShots += diff;
  }

  private void ShootSingle(Quaternion rotation) {
    GameObject newProjectile = Instantiate(projectilePrefab, shootPoint.position, rotation);
    newProjectile.SetActive(true);

    Ball projectileScript = newProjectile.GetComponent<Ball>();
    projectileScript.colorGroup = colorGroup;
  }
}
