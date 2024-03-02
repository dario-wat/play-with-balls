using UnityEngine;

public class ObjectCounterScript : MonoBehaviour
{
    void Update()
    {
        // Find all objects of type GameObject in the scene
        GameObject[] allObjects = GameObject.FindObjectsOfType<GameObject>();

        // Print the number of objects
        Debug.Log("Number of objects in the scene: " + allObjects.Length);
    }
}