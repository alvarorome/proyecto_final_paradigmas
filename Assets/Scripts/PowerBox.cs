using UnityEngine;

public class PowerBox : MonoBehaviour
{
    [SerializeField] private float lifeTime = 10f;
    [SerializeField] private int scoreBonus = 100;

    private void Start()
    {
        gameObject.tag = "Collectible";
        Destroy(gameObject, lifeTime);
    }

    private void Update()
    {
        if (GameManager.Instance == null || GameManager.Instance.IsGameOver) return;

        float speed = GameManager.Instance.GetEffectiveWorldSpeed();
        transform.position += Vector3.left * speed * Time.deltaTime;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player")) return;

        FindFirstObjectByType<PowerUpManager>()?.ActivateRandom();
        GameManager.Instance.AddScore(scoreBonus);

        Destroy(gameObject);
    }
}