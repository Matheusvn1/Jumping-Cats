using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [Header("Win condition")]
    public int fishToWin = 30;

    [Header("Difficulty (world speed ramps up over time)")]
    public float startSpeed = 3f;
    public float maxSpeed = 8f;
    public float speedIncreasePerSecond = 0.02f;

    [Header("UI")]
    public TextMeshProUGUI fishText;
    public GameObject gameOverPanel;
    public GameObject winPanel;

    public float CurrentSpeed { get; private set; }
    public bool IsPlaying { get; private set; }

    int fish;

    void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        Time.timeScale = 1f;
        CurrentSpeed = startSpeed;
        IsPlaying = true;
        if (gameOverPanel) gameOverPanel.SetActive(false);
        if (winPanel) winPanel.SetActive(false);
        UpdateUI();
    }

    void Update()
    {
        if (!IsPlaying) return;
        CurrentSpeed = Mathf.Min(maxSpeed, CurrentSpeed + speedIncreasePerSecond * Time.deltaTime);
    }

    public void AddFish()
    {
        if (!IsPlaying) return;
        fish++;
        UpdateUI();
        if (fish >= fishToWin) EndGame(true);
    }

    public void PlayerHit()
    {
        if (IsPlaying) EndGame(false);
    }

    void EndGame(bool won)
    {
        IsPlaying = false;
        Time.timeScale = 0f; 
        GameObject panel = won ? winPanel : gameOverPanel;
        if (panel) panel.SetActive(true);
    }

    void UpdateUI()
    {
        if (fishText) fishText.text = fish.ToString("00") + "x";
    }

    public void Retry()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void GoToCatSelect()
    {
        Time.timeScale = 1f;
        MainMenu.OpenCatSelect = true;
        SceneManager.LoadScene("MainMenu");
    }

    public void BackToMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("MainMenu");
    }
}
