using UnityEngine;

public class Blade : MonoBehaviour {

    public float minSlideVelocity = 2f;
    private Vector3 lastPos;
    private TrailRenderer tr;
    private SphereCollider col;

    [HideInInspector] public Vector2 sliceDirection;

    void Awake() {
        tr = GetComponent<TrailRenderer>();
        col = GetComponent<SphereCollider>();
        tr.enabled = false;
        col.enabled = false;
    }

    void Update() {
        if (Input.GetMouseButtonDown(0)) StartSlicing();
        else if (Input.GetMouseButtonUp(0)) StopSlicing();
        else if (Input.GetMouseButton(0)) ContinueSlicing();
    }

    void StartSlicing() {
        tr.enabled = true;
        col.enabled = false; 

        transform.position = GetMouseWorldPos();
        lastPos = transform.position;

        if (GameManager.Instance != null) {
            GameManager.Instance.StartNewSwipe();
        }
    }

    void StopSlicing() {
        tr.enabled = false;
        col.enabled = false;
    }

    void ContinueSlicing() {
        Vector3 newPos = GetMouseWorldPos();
        Vector2 movement = (newPos - lastPos);

        if (movement.magnitude > 0.01f) {
            sliceDirection = movement.normalized;
        }

        float velocity = movement.magnitude / Time.deltaTime;
        col.enabled = (velocity > minSlideVelocity);

        transform.position = newPos;
        lastPos = newPos;
    }

    Vector3 GetMouseWorldPos() {
        Vector3 mousePoint = Input.mousePosition;
        float distanceFromCamera = Mathf.Abs(Camera.main.transform.position.z - 0f); 
        mousePoint.z = distanceFromCamera;
        return Camera.main.ScreenToWorldPoint(mousePoint);
    }

    
    void OnTriggerEnter(Collider other) {
        //دشمنان جهت دار
        Enemy directional = other.GetComponent<Enemy>();
        if (directional != null) {
            return;
        }

        //دشمنان تقسیم شونده 
        SplitterEnemy splitter = other.GetComponent<SplitterEnemy>();
        if (splitter != null) {
            splitter.SplitSpirit();
            return;
        }

        //ارواح خوب
        FriendlySpirit friendly = other.GetComponent<FriendlySpirit>();
        if (friendly != null) {
            friendly.GetSlashed();
            return;
        }
    }
}