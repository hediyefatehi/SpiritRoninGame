using UnityEngine;

public class FriendlySpirit : MonoBehaviour {
    public float speed = 2f;
    private Vector3 centerPoint = Vector3.zero;

    public GameObject splashEffect;
    public AudioClip tapSound; 
    public AudioClip sliceSound;      
    private AudioSource audioSource;

    public void SetTarget(Vector3 target) {
        centerPoint = target;
    }

    void Update() {
        transform.position = Vector3.MoveTowards(transform.position, centerPoint, speed * Time.deltaTime);
        if (Vector3.Distance(transform.position, centerPoint) < 0.1f) {
            Destroy(gameObject);
        }
    }

    // Tap 
    private void OnMouseDown() {
        SaveSpirit();
    }

    void SaveSpirit() {
        if (tapSound != null) {
            AudioSource.PlayClipAtPoint(tapSound, transform.position);
        }

        // صدا زدن متد اضافه کردن جان از گیم منیجر
        if (GameManager.Instance != null) {
            GameManager.Instance.AddHealth();
        }
        Destroy(gameObject);
    }


    // وقتی سرعت برش زیاده در بلید فراخوانی میشه
    public void GetSlashed() {
         if (sliceSound != null) {
            AudioSource.PlayClipAtPoint(sliceSound, transform.position);
        }
        GameManager.Instance.TakeDamage(1);
        Destroy(gameObject);
        Instantiate(splashEffect, transform.position, Quaternion.identity);
    }


}


