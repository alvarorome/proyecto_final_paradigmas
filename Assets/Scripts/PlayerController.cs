using UnityEngine;

public class PlayerController : MonoBehaviour
{
    [Header("Movement")]
    [SerializeField] private float verticalSpeed = 2.8f;
    [SerializeField] private float topY = 4.5f;
    [SerializeField] private float bottomY = -4.5f;

    [Header("Refs")]
    [SerializeField] private Rigidbody2D rb;

    public bool IsAlive { get; private set; } = true;

    // Flags de power-ups
    public bool IsInverted { get; private set; }
    public bool IsGravityFlip { get; private set; }
    public bool IsToggleMode { get; private set; }
    public bool IsMini { get; private set; }

    private bool _toggleTop = false;

    private void Awake()
    {
        if (rb == null) rb = GetComponent<Rigidbody2D>();
        rb.gravityScale = 0f;
        rb.linearVelocity = Vector2.zero;
    }

    private void Update()
    {
        if (!IsAlive) return;
        if (GameManager.Instance != null && GameManager.Instance.IsGameOver) return;

        HandleMovement();
    }

    private void HandleMovement()
    {
        // Toggle: click alterna techo/suelo instantáneo
        if (IsToggleMode)
        {
            if (Input.GetMouseButtonDown(0) || Input.GetKeyDown(KeyCode.Space))
            {
                _toggleTop = !_toggleTop;
                if (_toggleTop) SnapToTop();
                else SnapToBottom();
            }
            return;
        }

        bool holding = Input.GetMouseButton(0) || Input.GetKey(KeyCode.Space);

        // GravityFlip: solo techo/suelo, sin pasar por medio (snap)
        if (IsGravityFlip)
        {
            if (holding) SnapToTop();
            else SnapToBottom();
            return;
        }

        // Normal / Inverted (movimiento continuo)
        float dir;
        if (!IsInverted)
            dir = holding ? 1f : -1f;
        else
            dir = holding ? -1f : 1f;

        float dy = dir * verticalSpeed * Time.deltaTime;
        MoveY(dy);
    }

    private void MoveY(float dy)
    {
        float newY = Mathf.Clamp(transform.position.y + dy, bottomY, topY);
        transform.position = new Vector3(transform.position.x, newY, transform.position.z);
    }

    private void SnapToTop()
    {
        transform.position = new Vector3(transform.position.x, topY, transform.position.z);
    }

    private void SnapToBottom()
    {
        transform.position = new Vector3(transform.position.x, bottomY, transform.position.z);
    }

    public void Die()
    {
        if (!IsAlive) return;
        IsAlive = false;
        rb.linearVelocity = Vector2.zero;
        GameManager.Instance.GameOver();
    }

    // Para hazards con Trigger
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!IsAlive) return;
        if (other.CompareTag("Hazard"))
        {
            Die();
        }
    }

    // PowerUp API
    public void SetMini(bool on)
    {
        IsMini = on;
        transform.localScale = on ? Vector3.one * 0.65f : Vector3.one;
    }

    public void SetInverted(bool on) => IsInverted = on;
    public void SetGravityFlip(bool on) => IsGravityFlip = on;
    public void SetToggleMode(bool on) => IsToggleMode = on;

    public void ResetModes()
    {
        IsInverted = false;
        IsGravityFlip = false;
        IsToggleMode = false;
        SetMini(false);
        _toggleTop = false;
    }
}
