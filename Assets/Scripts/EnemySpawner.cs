using UnityEngine;

public class EnemySpawner : MonoBehaviour {
    public GameObject[] enemySpirit; 
    public float spawnRate = 2f;
    public float spawnRadius = 12f; 

    void Start() {
        InvokeRepeating("SpawnGhost", 1f, spawnRate);
    }

    void SpawnGhost() {
        if (enemySpirit.Length == 0) return;

       
        int randomIndex = Random.Range(0, enemySpirit.Length);
        GameObject selectedPrefab = enemySpirit[randomIndex];

        float angle = Random.Range(0, Mathf.PI * 2);
        Vector3 spawnPos = new Vector3(Mathf.Cos(angle), Mathf.Sin(angle), 0) * spawnRadius;

        // ظاهر کردن روح
        GameObject newSpirit = Instantiate(selectedPrefab, spawnPos, Quaternion.identity);
        newSpirit.transform.localScale = new Vector3(0.3f, 0.3f, 0.3f);
        
        Enemy enemyScript = newSpirit.GetComponent<Enemy>();
        if (enemyScript != null) {
            enemyScript.centerTarget = Vector3.zero; // رفتن روح ها به سمت در (0,0,0)
        }
    }
}
