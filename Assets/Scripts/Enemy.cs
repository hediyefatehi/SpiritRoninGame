using UnityEngine;

public class Enemy : MonoBehaviour {


    public Vector3 centerTarget = Vector3.zero;
    public float speed = 2f;

    public GameObject splashEffect;
    public GameObject sparkPrefab;

    public Vector2 requiredDirection; 
    public float strictness = 0.5f;   

    public AudioClip armorClangSound; 
    public AudioClip sliceSound;      
    private AudioSource audioSource;

    void Start() {
        audioSource = gameObject.AddComponent<AudioSource>();
    }

    void Update() {
        transform.position = Vector3.MoveTowards(transform.position, centerTarget, speed * Time.deltaTime);

        if (Vector3.Distance(transform.position, centerTarget) < 0.2f) {
            GameManager.Instance.TakeDamage(1); 
            Destroy(gameObject);
        }
    }

    void OnTriggerEnter(Collider other) {
        if (other.CompareTag("Player")) {
            Blade blade = other.GetComponent<Blade>();
            if (blade == null) return;


            // محاسبه زاویه خط برش با زاویه فلش روی روح
            float alignment = Vector2.Dot(blade.sliceDirection, requiredDirection.normalized);

            if (alignment > strictness) {
                Die();
            } else {
                BlockAttack(alignment);
            }
        }
    }

    void BlockAttack(float alignment) {
        if (armorClangSound != null) {
            audioSource.PlayOneShot(armorClangSound);
        }
        
        Vector3 spawnPosition = new Vector3(transform.position.x, transform.position.y, -2f);
         Instantiate(sparkPrefab, spawnPosition, Quaternion.identity); 
    }


    void Die() {
         if (sliceSound != null) {
            AudioSource.PlayClipAtPoint(sliceSound, transform.position);
        }
        GameManager.Instance.AddScore(50); 
        Destroy(gameObject);
        Instantiate(splashEffect, transform.position, Quaternion.identity);
    }
}


