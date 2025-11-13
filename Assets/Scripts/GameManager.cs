using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    public GameObject gameOverPanel;
    public TextMeshProUGUI scoreText;
    public TextMeshProUGUI finalScoreText;
    public Button restartButton;

    public float score = 0f;
    private bool isGameOver = false;
    public Transform player;

    void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    void Start()
    {
        SetupUI();
        ResetGame();
    }

    void SetupUI()
    {
        if (gameOverPanel == null) gameOverPanel = GameObject.Find("GameOverPanel");
        if (scoreText == null) scoreText = GameObject.Find("ScoreText")?.GetComponent<TextMeshProUGUI>();
        
        if (finalScoreText == null || restartButton == null)
        {
            GameObject panel = GameObject.Find("GameOverPanel");
            if (panel)
            {
                finalScoreText = panel.transform.Find("FinalScoreText")?.GetComponent<TextMeshProUGUI>();
                restartButton = panel.transform.Find("RestartButton")?.GetComponent<Button>();
            }
        }

        if (restartButton)
        {
            restartButton.onClick.RemoveAllListeners();
            restartButton.onClick.AddListener(RestartGame);
        }
        if (gameOverPanel) gameOverPanel.SetActive(false);
    }

    void ResetGame()
    {
        score = 0f;
        isGameOver = false;
        Time.timeScale = 1f;
        player = GameObject.FindGameObjectWithTag("Player")?.transform;
    }

   void Update()
{
    if (!isGameOver && player)
    {
        score = Mathf.Max(score, player.position.y + 6f);
        if (scoreText) scoreText.text = "Score: " + Mathf.FloorToInt(score);
       
        LavaRise lava = FindObjectOfType<LavaRise>();
        if (lava) 
        {
            lava.riseSpeed = Mathf.Clamp(1f + (score / 800f), 1f, 4f);  // Maks 4x
        }
    }
}
    public void GameOver()
    {
        if (isGameOver) return;
        isGameOver = true;
        if (gameOverPanel)
        {
            gameOverPanel.SetActive(true);
            if (finalScoreText) finalScoreText.text = "Final Score: " + Mathf.FloorToInt(score);
        }
        Time.timeScale = 0f;
    }

    public void RestartGame()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);  // ✅ NOM BO'YINCHA
    }
}