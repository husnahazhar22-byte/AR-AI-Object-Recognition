
using UnityEngine;

public class ObjectSpawner : MonoBehaviour
{
    [Header("Object Prefabs")]
    public GameObject cupPrefab;
    public GameObject bottlePrefab;

    [Header("Spawn Settings")]
    public Transform spawnPoint;

    private GameObject currentObject;

    public void SpawnObject(string objectName)
    {
        GameObject selectedPrefab = null;

        if (objectName == "cup")
        {
            selectedPrefab = cupPrefab;
        }
        else if (objectName == "bottle")
        {
            selectedPrefab = bottlePrefab;
        }

        if (selectedPrefab == null)
        {
            Debug.LogWarning("No prefab found for: " + objectName);
            return;
        }

        // Remove the previous object
        if (currentObject != null)
        {
            Destroy(currentObject);
        }

        // Spawn the new object
        currentObject = Instantiate(
            selectedPrefab,
            spawnPoint.position,
            spawnPoint.rotation,
            spawnPoint
        );

        Debug.Log("Spawned object: " + objectName);
    }
}
