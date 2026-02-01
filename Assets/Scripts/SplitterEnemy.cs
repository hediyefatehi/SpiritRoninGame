using UnityEngine;
using System.Collections; 
public class SplitterEnemy : MonoBehaviour
{
    public GameObject smallSplitterPrefab;
    public float speed = 2.5f;
    private Vector3 centerPoint = Vector3.zero;
    private bool isInvincible = false; 
    public GameObject splashEffect;

    public AudioClip sliceSound;     
    private AudioSource audioSource;

    public void SetTarget(Vector3 target) {
        centerPoint = target;
    }

    //  نیم ثانیه ضدضرب شدن روح کوچولو ها
    public void EnableInvincibility(float duration) {
        StartCoroutine(InvincibilityRoutine(duration));
    }

    IEnumerator InvincibilityRoutine(float duration) {
        isInvincible = true;
        yield return new WaitForSeconds(duration);
        isInvincible = false;
    }

    void Update() {
        transform.position = Vector3.MoveTowards(transform.position, centerPoint, speed * Time.deltaTime);

        if (Vector3.Distance(transform.position, centerPoint) < 0.1f) {
            GameManager.Instance.TakeDamage(1);
            Destroy(gameObject);
        }
    }

    public void SplitSpirit() {
        if (isInvincible) return;

        SpawnSmallSpirits();
         if (sliceSound != null) {
            AudioSource.PlayClipAtPoint(sliceSound, transform.position);
        }
        GameManager.Instance.AddScore(50);
        Destroy(gameObject);
        Instantiate(splashEffect, transform.position, Quaternion.identity);
    }

    private void SpawnSmallSpirits() {
        if (smallSplitterPrefab == null) return;

        for (int i = 0; i < 2; i++) {
            float offset = (i == 0) ? 1f : -1f; 
            Vector3 spawnPos = transform.position + new Vector3(offset, 0, 0);

            GameObject smallSpirit = Instantiate(smallSplitterPrefab, spawnPos, Quaternion.identity);
            
            SplitterEnemy smallScript = smallSpirit.GetComponent<SplitterEnemy>();
            if (smallScript != null) {
                smallScript.SetTarget(centerPoint);
                smallScript.speed = this.speed * 1.5f;
                smallScript.EnableInvincibility(0.5f);
            }
        }
    }
}