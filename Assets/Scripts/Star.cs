using UnityEngine;

public class Star : MonoBehaviour
{
    [Header("Score")]
    [SerializeField] private int value = 1;
    [SerializeField] private int scoreBonus = 25;

    [Header("Despawn")]
    [Tooltip("Se destruye cuando sale de la pantalla por la izquierda")]
    [SerializeField] private float destroyX = -20f;

    private void Start()
    {
        gameObject.tag = "Collectible";
    }

    private void Update()
    {
        if (GameManager.Instance == null || GameManager.Instance.IsGameOver) return;

        float speed = GameManager.Instance.GetEffectiveWorldSpeed();
        transform.position += Vector3.left * speed * Time.unscaledDeltaTime;

        if (transform.position.x < destroyX)
        {
            Destroy(gameObject);
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player")) return;

        GameManager.Instance.AddStars(value);
        GameManager.Instance.AddScore(scoreBonus);
        Destroy(gameObject);
    }
}