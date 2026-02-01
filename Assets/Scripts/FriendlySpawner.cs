using UnityEngine;

public class FriendlySpawner : MonoBehaviour {
    public GameObject friendlyPrefab; 
    public float spawnRate = 5f;     
    public float spawnRadius = 12f;

    void Start() {
        // شروع این اسپانر با کمی تاخیر 
        InvokeRepeating("SpawnFriendly", 3f, spawnRate);
    }

    void SpawnFriendly() {
        if (friendlyPrefab == null) return;

        float angle = Random.Range(0, Mathf.PI * 2);
        Vector3 spawnPos = new Vector3(Mathf.Cos(angle), Mathf.Sin(angle), 0) * spawnRadius;

        GameObject newFriendly = Instantiate(friendlyPrefab, spawnPos, Quaternion.identity);
        
        newFriendly.transform.localScale = new Vector3(0.3f, 0.3f, 0.3f);
        
        FriendlySpirit friendlyScript = newFriendly.GetComponent<FriendlySpirit>();
        if (friendlyScript != null) {
            friendlyScript.SetTarget(Vector3.zero);
        }
    }
}
