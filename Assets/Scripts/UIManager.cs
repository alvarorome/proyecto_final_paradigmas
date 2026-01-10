using UnityEngine;
using TMPro;

public class UIManager : MonoBehaviour
{
    [Header("HUD")]
    [SerializeField] private TMP_Text textPoint;
    [SerializeField] private TMP_Text textStar;

    [Header("Game Over")]
    [SerializeField] private GameObject gameOverPanel;

    private void OnEnable()
    {
        UIEvents.ScoreChanged += UpdatePoints;
        UIEvents.StarsChanged += UpdateStars;
        UIEvents.GameOverChanged += ToggleGameOver;
    }

    private void OnDisable()
    {
        UIEvents.ScoreChanged -= UpdatePoints;
        UIEvents.StarsChanged -= UpdateStars;
        UIEvents.GameOverChanged -= ToggleGameOver;
    }

    private void Start()
    {
        if (gameOverPanel != null)
            gameOverPanel.SetActive(false);

        UpdatePoints(0);
        UpdateStars(0);
    }

    private void UpdatePoints(int points)
    {
        if (textPoint != null)
            textPoint.text = $"Points score: {points}";
    }

    private void UpdateStars(int stars)
    {
        if (textStar != null)
            textStar.text = $"Star score: {stars}";
    }

    private void ToggleGameOver(bool show)
    {
        if (gameOverPanel != null)
            gameOverPanel.SetActive(show);
    }

    // BOTONES
    public void ButtonRestart()
    {
        if (GameManager.Instance != null)
            GameManager.Instance.Restart();
    }

    public void ButtonQuit()
    {
        Application.Quit();
    }
}