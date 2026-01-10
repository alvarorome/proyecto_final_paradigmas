using UnityEngine;

public class LaserSpawner : MonoBehaviour
{
    [Header("Prefab")]
    [SerializeField] private GameObject laserPrefab;

    [Header("Camera")]
    [SerializeField] private Camera cam;
    [SerializeField] private float spawnOffsetX = 2.5f;

    [Header("Timing")]
    [SerializeField] private float spawnInterval = 1.8f;
    [SerializeField] private float intervalJitter = 0.4f;

    [Header("Y Range")]
    [SerializeField] private float minY = -3f;
    [SerializeField] private float maxY = 3f;
    [SerializeField] private float minYSeparation = 1.2f;

    [Header("Rotation")]
    [Tooltip("Full random rotation (0–360)")]
    [SerializeField] private bool fullRandomRotation = true;

    [Header("Scale")]
    [SerializeField] private float laserScale = 0.9f;

    private float _timer;
    private float _lastSpawnY = 999f;

    private void Awake()
    {
        if (cam == null) cam = Camera.main;
        _timer = NextInterval();
    }

    private void Update()
    {
        if (GameManager.Instance == null || GameManager.Instance.IsGameOver)
            return;

        float speedFactor = GameManager.Instance.GetEffectiveWorldSpeed() / 6f;
        _timer -= Time.deltaTime * speedFactor;

        if (_timer <= 0f)
        {
            _timer = NextInterval();
            SpawnLaser();
        }
    }

    private float NextInterval()
    {
        float t = spawnInterval + Random.Range(-intervalJitter, intervalJitter);
        return Mathf.Max(0.8f, t);
    }

    private void SpawnLaser()
    {
        float camHalfWidth = cam.orthographicSize * cam.aspect;
        float spawnX = cam.transform.position.x + camHalfWidth + spawnOffsetX;

        float y = Random.Range(minY, maxY);
        int safety = 0;
        while (Mathf.Abs(y - _lastSpawnY) < minYSeparation && safety < 10)
        {
            y = Random.Range(minY, maxY);
            safety++;
        }

        float rotZ;

        if (fullRandomRotation)
        {
            rotZ = Random.Range(0f, 360f);
        }
        else
        {
            rotZ = Random.Range(-60f, 60f);
        }

        GameObject laser = Instantiate(
            laserPrefab,
            new Vector3(spawnX, y, 0f),
            Quaternion.Euler(0f, 0f, rotZ)
        );

        laser.transform.localScale = Vector3.one * laserScale;
        _lastSpawnY = y;
    }
}