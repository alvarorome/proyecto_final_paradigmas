using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [Header("HUD (TextMeshPro)")]
    [SerializeField] private TMP_Text pointsText;
    [SerializeField] private TMP_Text starsText;

    [Header("Game Over UI")]
    [SerializeField] private GameObject gameOverPanel;
    [SerializeField] private TMP_Text finalPointsText; // opcional (puede ser null)

    [Header("Star objective")]
    [SerializeField] private int starsToSpawnPowerBox = 20;

    [Header("World Speed / Points over time (optional)")]
    [SerializeField] private float baseWorldSpeed = 6f;
    [SerializeField] private float speedIncreasePerSecond = 0.15f;

    [Header("Refs")]
    [SerializeField] private ItemSpawner itemSpawner; // arrástralo aquí (o lo busca)
    [SerializeField] private PlayerController player; // arrástralo aquí (o lo busca)

    [SerializeField] private AudioClip gameplayMusic;

    public bool IsGameOver { get; private set; }
    public float WorldSpeed { get; private set; }

    private int _points;
    private int _stars;

    // modificador temporal de velocidad (por powerup slow)
    private float _speedMultiplier = 1f;
    private float _speedMultiplierTimer = 0f;

    private void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;
    }

    private void Start()
    {
        if (itemSpawner == null) itemSpawner = FindFirstObjectByType<ItemSpawner>();
        if (player == null) player = FindFirstObjectByType<PlayerController>();

        StartRun();
    }

    private void Update()
    {
        if (IsGameOver) return;

        // dificultad: sube velocidad con el tiempo (esto NO debe afectar a cantidad de spawns, solo a movimiento)
        WorldSpeed += speedIncreasePerSecond * Time.deltaTime;

        // Slow temporal
        if (_speedMultiplierTimer > 0f)
        {
            _speedMultiplierTimer -= Time.deltaTime;
            if (_speedMultiplierTimer <= 0f) _speedMultiplier = 1f;
        }

        // points por tiempo (opcional)
        float effectiveSpeed = GetEffectiveWorldSpeed();
        _points += Mathf.RoundToInt(effectiveSpeed * Time.deltaTime * 10f);

        RefreshHUD();
    }

    public float GetEffectiveWorldSpeed()
    {
        return WorldSpeed * _speedMultiplier;
    }

    // --- LIFECYCLE ---
    public void StartRun()
    {
        IsGameOver = false;

        WorldSpeed = baseWorldSpeed;
        _points = 0;
        _stars = 0;

        _speedMultiplier = 1f;
        _speedMultiplierTimer = 0f;
        AudioManager.Instance.PlayGameplayMusic(gameplayMusic);
        if (gameOverPanel != null) gameOverPanel.SetActive(false);

        RefreshHUD();
    }

    public void GameOver()
    {
        if (IsGameOver) return;
        IsGameOver = true;

        if (gameOverPanel != null) gameOverPanel.SetActive(true);
        if (finalPointsText != null) finalPointsText.text = $"{_points}";
    }

    public void Restart()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    // --- SCORE API (lo llaman las estrellas, etc.) ---
    public void AddStars(int amount = 1)
    {
        if (IsGameOver) return;

        _stars += amount;

        if (_stars >= starsToSpawnPowerBox)
        {
            _stars = 0;
            if (itemSpawner == null) itemSpawner = FindFirstObjectByType<ItemSpawner>();
            itemSpawner?.RequestPowerBoxSpawn();
        }

        RefreshHUD();
    }

    public void AddScore(int amount)
    {
        if (IsGameOver) return;

        _points += amount;
        RefreshHUD();
    }

    // --- POWERUP API ---
    public void ApplySlow(float multiplier, float duration)
    {
        _speedMultiplier = Mathf.Clamp(multiplier, 0.1f, 1f);
        _speedMultiplierTimer = Mathf.Max(0f, duration);
    }

    // --- UI helpers ---
    private void RefreshHUD()
    {
        if (pointsText != null) pointsText.text = $"{_points}";
        if (starsText != null) starsText.text = $"{_stars}/{starsToSpawnPowerBox}";
    }

    // --- BUTTONS (para OnClick del UI Button) ---
    public void RestartFromClick()
    {
        Restart();
    }

    public void ButtonQuit()
    {
        Application.Quit();
    }
}