using UnityEngine;

public class PowerUpManager : MonoBehaviour
{
    [SerializeField] private PlayerController player;

    [Header("PowerUp Audio")]
    [SerializeField] private AudioClip powerUpSound;

    [Header("Duration")]
    [SerializeField] private float powerUpDuration = 15f;

    [Header("Slow Settings")]
    [SerializeField] private float slowMultiplier = 0.6f;

    private PowerUpType? _active = null;
    private float _timer = 0f;

    private void Awake()
    {
        if (player == null)
            player = FindFirstObjectByType<PlayerController>();
    }

    private void Update()
    {
        if (_active == null) return;
        if (GameManager.Instance.IsGameOver) return;

        _timer -= Time.deltaTime;
        if (_timer <= 0f)
        {
            Deactivate();
        }
    }

    public void ActivateRandom()
    {
        var values = (PowerUpType[])System.Enum.GetValues(typeof(PowerUpType));
        Activate(values[Random.Range(0, values.Length)]);
    }

    public void Activate(PowerUpType type)
    {
        Deactivate();

        _active = type;
        _timer = powerUpDuration;

        player.ResetModes();

        switch (type)
        {
            case PowerUpType.Slow:
                GameManager.Instance.ApplySlow(slowMultiplier, powerUpDuration);
                break;

            case PowerUpType.Mini:
                player.SetMini(true);
                break;

            case PowerUpType.InvertedControls:
                player.SetInverted(true);
                break;

            case PowerUpType.GravityFlip:
                player.SetGravityFlip(true);
                break;

            case PowerUpType.ToggleMode:
                player.SetToggleMode(true);
                break;
        }

        AudioManager.Instance.PlaySFX(powerUpSound);

        UIEvents.OnPowerUpActivated?.Invoke(type, powerUpDuration);
    }

    public void Deactivate()
    {
        if (_active == null) return;

        player.ResetModes();
        _active = null;
        _timer = 0f;
    }
}