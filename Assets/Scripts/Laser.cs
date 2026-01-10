using UnityEngine;

public class Laser : MonoBehaviour
{
    [SerializeField] private float lifeTime = 12f;

    private void Start()
    {
        // Asegúrate de que el prefab tenga también el Tag "Hazard" (o se lo pones aquí)
        gameObject.tag = "Hazard";
        Destroy(gameObject, lifeTime);
    }

    private void Update()
    {
        if (GameManager.Instance == null || GameManager.Instance.IsGameOver) return;

        float speed = GameManager.Instance.GetEffectiveWorldSpeed();
        transform.position += Vector3.left * speed * Time.deltaTime;
    }
}