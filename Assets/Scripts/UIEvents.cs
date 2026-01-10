using System;

public static class UIEvents
{
    public static event Action<int> ScoreChanged;
    public static event Action<int> StarsChanged;
    public static event Action<bool> GameOverChanged;
    public static Action<int> OnScoreChanged;
    public static Action<PowerUpType, float> OnPowerUpActivated;


    public static void RaiseScoreChanged(int score)
    {
        ScoreChanged?.Invoke(score);
    }

    public static void RaiseStarsChanged(int stars)
    {
        StarsChanged?.Invoke(stars);
    }

    public static void RaiseGameOver(bool gameOver)
    {
        GameOverChanged?.Invoke(gameOver);
    }
}