using UnityEngine;
using TMPro;
using System.Collections;

public class GameManager : MonoBehaviour {
    public static GameManager Instance;
    public GameOverManager gameOverManagerScript; 
    public GameObject comboPanel;

    public int score = 0;
    public int health = 5;

    private int spiritsSlashedInCurrentSwipe = 0; // تعداد ارواحی که در این حرکت شمشیر زده شدند
    public TextMeshProUGUI comboText;

    public TextMeshProUGUI scoreText;
    public GameObject[] heartImages;

    void Awake() {
        if (Instance == null) Instance = this;
    }

    void Start() {
        UpdateUI();
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape)) 
        {
            Application.Quit();
        }
    }

    public void StartNewSwipe() {
        spiritsSlashedInCurrentSwipe = 0;
    }

    public void AddScore(int amount) {
        AddScoreFromSlicing(amount);
    }

    public void AddScoreFromSlicing(int baseAmount) {
        spiritsSlashedInCurrentSwipe++;

        // افزایش امتیاز با کمبو
        int bonus = spiritsSlashedInCurrentSwipe > 1 ? spiritsSlashedInCurrentSwipe * 10 : 0;
        score += baseAmount + bonus;

        // نمایش پیام کمبو 
        if (spiritsSlashedInCurrentSwipe > 1) {
            ShowComboMessage(spiritsSlashedInCurrentSwipe);
        }
        UpdateUI();
    }

    IEnumerator StartSlowMotion(float duration)
    {
        comboPanel.SetActive(true);
        Time.timeScale = 0.5f; 
        Time.fixedDeltaTime = 0.02f * Time.timeScale; 
        yield return new WaitForSecondsRealtime(duration); 
        Time.timeScale = 1f;
        Time.fixedDeltaTime = 0.02f;
        comboPanel.SetActive(false);
    }

    void ShowComboMessage(int count) {
        if (comboText != null) {
            string message = "";
            if (count == 2) message = "DOUBLE KILL!";
            else if (count == 3) message = "TRIPLE SLASH!!";
            else{ 
                message = "ULTRA COMBO!!!";
                StartCoroutine(StartSlowMotion(5f)); 
            }

            comboText.text = message;
            comboText.gameObject.SetActive(true);

            Animator anim = comboText.GetComponent<Animator>();
            if (anim != null) {
                anim.Play("ComboAnimation", -1, 0f); 
            }
            CancelInvoke("HideComboText");
            Invoke("HideComboText", 1.2f); 
        }
    }

    void HideComboText() {
        if(comboText != null) comboText.gameObject.SetActive(false);
    }

    public void TakeDamage(int damage) {
        health -= damage;
        if (health < 0) health = 0;
        UpdateUI();
        if (health <= 0) GameOver();
    }

    public void AddHealth() {
        if (health < 5) { health++; UpdateUI(); }
    }

    void UpdateUI() {
        if (scoreText != null) scoreText.text = "Score: " + score;
        for (int i = 0; i < heartImages.Length; i++) {
            if (heartImages[i] != null) heartImages[i].SetActive(i < health);
        }
    }

    void GameOver() {
        Debug.Log("Game Over!");
        Time.timeScale = 0;
        // پیدا کردن دوربین و قطع کردن صدای زمینه
        AudioSource cameraAudio = Camera.main.GetComponent<AudioSource>();
        if (cameraAudio != null)
         {
        cameraAudio.Stop(); 
        }

        gameOverManagerScript.ShowGameOver(score);
        
    }


}


