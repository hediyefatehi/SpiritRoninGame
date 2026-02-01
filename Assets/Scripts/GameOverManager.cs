using UnityEngine;
using UnityEngine.SceneManagement; 
using TMPro;
using UnityEngine.UI;
using System.Collections;

public class GameOverManager : MonoBehaviour
{
    public GameObject gameOverPanel;
    public TextMeshProUGUI scoreText;      
    public TextMeshProUGUI highScoreText;  
    public AudioClip GameoverSound;      
    public AudioClip highScoreSound;
    private AudioSource audioSource;

    public TextMeshProUGUI gameOverText; 
    public Image spiritImage;
    public Sprite happyspirit; 

        void Start() {
        audioSource = gameObject.AddComponent<AudioSource>();
    }

    public void ShowGameOver(int currentScore)
    {
        
                //  نمایش امتیاز فعلی
        scoreText.text = "Your Score: " + currentScore.ToString();

        //  دریافت بالاترین امتیاز ذخیره شده از قبل
        int savedHighScore = PlayerPrefs.GetInt("HighScore", 0);

        // 
        if (currentScore > savedHighScore)
        {
            savedHighScore = currentScore;
            PlayerPrefs.SetInt("HighScore", savedHighScore);
            gameOverText.text = "New High Score!";
            gameOverText.color = Color.green;
            spiritImage.sprite = happyspirit;
            audioSource.PlayOneShot(highScoreSound);

        }
        else
        {audioSource.PlayOneShot(GameoverSound);}

        highScoreText.text = "High Score: " + savedHighScore.ToString();
        gameOverPanel.SetActive(true);
        Time.timeScale = 0f; 
    }

    public void RestartGame()
    {
        Time.timeScale = 1f; 
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    
    public void RevivePlayer()
    {
        AudioListener.pause = false;
        AudioListener.volume = 1f;
        gameOverPanel.SetActive(false); 
        GameManager gm = FindObjectOfType<GameManager>();
        if (gm != null)
        {
            gm.health = 5; 
        }

        //  پیدا کردن موزیک روی دوربین
        AudioSource backgroundMusic = Camera.main.GetComponent<AudioSource>();
        if (backgroundMusic != null)
        {
            if (!backgroundMusic.isPlaying)
            {
                backgroundMusic.Play(); 
            }
            backgroundMusic.mute = false; 
        }

        StartCoroutine(SlowMotionPowerUp());
        Debug.Log("Sound Restored and Game Resumed!");
    }

    // یه اسلوموشن موقع شروع مجدد بعد تبلیغ
    IEnumerator SlowMotionPowerUp()
    {
        Time.timeScale = 0.5f; 
        Time.fixedDeltaTime = 0.02f * Time.timeScale; 
        yield return new WaitForSecondsRealtime(5f); 
        Time.timeScale = 1f; 
        Time.fixedDeltaTime = 0.02f;
    }
}


