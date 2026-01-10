using UnityEngine;

public class StarSpawner : MonoBehaviour
{
    [Header("Prefab")]
    [SerializeField] private GameObject starPrefab;

    [Header("Camera")]
    [SerializeField] private Camera cam;
    [SerializeField] private float spawnOffsetX = 2f;

    [Header("Timing")]
    [SerializeField] private float spawnInterval = 0.9f;
    [SerializeField] private float intervalJitter = 0.15f;

    [Header("Groups")]
    [Range(0f, 1f)]
    [SerializeField] private float groupChance = 0.85f;
    [SerializeField] private int minGroupCount = 3;
    [SerializeField] private int maxGroupCount = 6;
    [SerializeField] private float groupSpacing = 0.75f;

    [Header("Y Lanes")]
    [SerializeField] private float[] lanesY = { -2.5f, -1f, 0.5f, 2f };
    [SerializeField] private float minYSeparation = 0.8f;

    [Header("Scale")]
    [SerializeField] private float starScale = 0.1f; 

    private float _timer;
    private float _lastSpawnX = float.NegativeInfinity;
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
            SpawnStarEvent();
        }
    }

    private float NextInterval()
    {
        float t = spawnInterval + Random.Range(-intervalJitter, intervalJitter);
        return Mathf.Max(0.35f, t);
    }

    private void SpawnStarEvent()
    {
        float camHalfWidth = cam.orthographicSize * cam.aspect;
        float spawnX = cam.transform.position.x + camHalfWidth + spawnOffsetX;

        if (spawnX < _lastSpawnX + 1.5f)
            spawnX = _lastSpawnX + 1.5f;

        float y = lanesY[Random.Range(0, lanesY.Length)];
        int safety = 0;
        while (Mathf.Abs(y - _lastSpawnY) < minYSeparation && safety < 10)
        {
            y = lanesY[Random.Range(0, lanesY.Length)];
            safety++;
        }

        if (Random.value > groupChance)
        {
            SpawnSingle(spawnX, y);
            _lastSpawnX = spawnX;
            _lastSpawnY = y;
            return;
        }

        int count = Random.Range(minGroupCount, maxGroupCount + 1);
        bool diagonal = Random.value < 0.3f;
        float stepY = diagonal ? Random.Range(-0.35f, 0.35f) : 0f;

        for (int i = 0; i < count; i++)
        {
            float x = spawnX + i * groupSpacing;
            float finalY = y + i * stepY;
            SpawnSingle(x, finalY);
        }

        _lastSpawnX = spawnX + (count - 1) * groupSpacing;
        _lastSpawnY = y;
    }

    private void SpawnSingle(float x, float y)
    {
        GameObject star = Instantiate(
            starPrefab,
            new Vector3(x, y, 0f),
            Quaternion.identity
        );

        star.transform.localScale = Vector3.one * starScale;
    }
}