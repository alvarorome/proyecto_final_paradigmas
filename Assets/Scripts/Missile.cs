using UnityEngine;

[RequireComponent(typeof(Collider2D))]
public class Missile : MonoBehaviour
{
    [SerializeField] private float speed = 10f;
    [SerializeField] private float lifeTime = 6f;

    private Vector2 _dir = Vector2.left;

    private void Start()
    {
        transform.localScale = Vector3.one * 0.15f;

        gameObject.tag = "Hazard";

        var col = GetComponent<Collider2D>();
        col.isTrigger = true;

        Destroy(gameObject, lifeTime);
    }

    public void SetDirection(Vector2 dir)
    {
        _dir = (dir.sqrMagnitude < 0.001f) ? Vector2.left : dir.normalized;
    }

    private void Update()
    {
        if (GameManager.Instance != null && GameManager.Instance.IsGameOver) return;

        transform.position += (Vector3)(_dir * speed * Time.deltaTime);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player")) return;

        var pc = other.GetComponent<PlayerController>();
        if (pc != null) pc.Die();

        Destroy(gameObject);
    }
}