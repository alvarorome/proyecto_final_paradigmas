using UnityEngine;

public class ItemSpawner : MonoBehaviour
{
    [Header("Prefab")]
    [SerializeField] private GameObject itemPrefab;

    [Header("Camera")]
    [SerializeField] private Camera cam;
    [SerializeField] private float spawnOffsetX = 2.5f;

    [Header("Y Range")]
    [SerializeField] private float minY = -2.5f;
    [SerializeField] private float maxY = 2.5f;

    [Header("Scale")]
    [SerializeField] private float itemScale = 0.5f;

    private bool _spawnRequested = false;

    private void Awake()
    {
        if (cam == null) cam = Camera.main;
    }

    private void Update()
    {
        if (GameManager.Instance == null || GameManager.Instance.IsGameOver)
            return;

        if (_spawnRequested)
        {
            SpawnItem();
            _spawnRequested = false;
        }
    }

    public void RequestPowerBoxSpawn()
    {
        _spawnRequested = true;
    }

    private void SpawnItem()
    {
        float camHalfWidth = cam.orthographicSize * cam.aspect;
        float spawnX = cam.transform.position.x + camHalfWidth + spawnOffsetX;
        float y = Random.Range(minY, maxY);

        GameObject item = Instantiate(
            itemPrefab,
            new Vector3(spawnX, y, 0f),
            Quaternion.identity
        );

        item.transform.localScale = Vector3.one * itemScale;
    }
}