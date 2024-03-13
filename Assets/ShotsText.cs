using TMPro;
using UnityEngine;

public class ShotsText : MonoBehaviour {

    private TextMeshProUGUI textComponent;

    void Start() {
        textComponent = GetComponent<TextMeshProUGUI>();
    }

    void Update() {
        if (textComponent.text == "0") {
            transform.parent.gameObject.SetActive(false);
        } else {
            transform.parent.gameObject.SetActive(true);
        }
    }
}
