using UnityEngine;

public class DroneAI : MonoBehaviour
{
    [Header("Refs")]
    [SerializeField] private Transform player;
    [SerializeField] private GameObject missilePrefab;

    [Header("Follow (aim by position)")]
    [SerializeField] private float followSpeed = 3.5f;
    [SerializeField] private float minY = -3.2f;
    [SerializeField] private float maxY = 3.2f;

    [Header("Shoot")]
    [SerializeField] private float shootCooldown = 2.0f;
    [SerializeField] private float firstShotDelay = 1.0f;

    private float _shootTimer;

    private void Start()
    {
        _shootTimer = firstShotDelay;

        if (player == null)
        {
            // mejor por tag si lo tienes
            var p = GameObject.FindGameObjectWithTag("Player");
            if (p != null) player = p.transform;
            else
            {
                var pc = FindFirstObjectByType<PlayerController>();
                if (pc != null) player = pc.transform;
            }
        }
    }

    private void Update()
    {
        if (GameManager.Instance != null && GameManager.Instance.IsGameOver) return;
        if (player == null) return;

        FollowPlayerY();
        HandleShooting();
    }

    private void FollowPlayerY()
    {
        float targetY = Mathf.Clamp(player.position.y, minY, maxY);
        float newY = Mathf.MoveTowards(transform.position.y, targetY, followSpeed * Time.deltaTime);
        transform.position = new Vector3(transform.position.x, newY, transform.position.z);
    }

    private void HandleShooting()
    {
        if (missilePrefab == null) return;

        _shootTimer -= Time.deltaTime;
        if (_shootTimer <= 0f)
        {
            _shootTimer = shootCooldown;
            ShootStraight();
        }
    }

    private void ShootStraight()
    {
        GameObject go = Instantiate(missilePrefab, transform.position, Quaternion.identity);

        // Si el script Missile está en un hijo, usa GetComponentInChildren
        Missile m = go.GetComponent<Missile>();
        if (m == null) m = go.GetComponentInChildren<Missile>();

        if (m == null)
        {
            Debug.LogError("El prefab del misil NO tiene el script Missile (ni en raíz ni en hijos).");
            Destroy(go);
            return;
        }

        // Disparo recto (horizontal): si el dron está a la derecha del player, dispara a la izquierda
        float dirX = (player.position.x < transform.position.x) ? -1f : 1f;
        m.SetDirection(new Vector2(dirX, 0f));
    }
}