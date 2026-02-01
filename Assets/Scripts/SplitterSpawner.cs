using UnityEngine;

public class SplitterSpawner : MonoBehaviour {

    public GameObject splitterSpiritPrefab; 

    public float spawnRate = 3f; 
    public float spawnRadius = 12f; 
    void Start() {
        InvokeRepeating("SpawnSplitter", 1f, spawnRate);
    }

    void SpawnSplitter() {
        if (splitterSpiritPrefab == null) return;

        float angle = Random.Range(0, Mathf.PI * 2);
        Vector3 spawnPos = new Vector3(Mathf.Cos(angle), Mathf.Sin(angle), 0) * spawnRadius;

        GameObject newSpirit = Instantiate(splitterSpiritPrefab, spawnPos, Quaternion.identity);
        
        newSpirit.transform.localScale = new Vector3(0.3f, 0.3f, 0.3f);

        SplitterEnemy splitterScript = newSpirit.GetComponent<SplitterEnemy>();
        if (splitterScript != null) {
            splitterScript.SetTarget(Vector3.zero);
        }
    }
}