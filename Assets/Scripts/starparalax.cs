using UnityEngine;

public class StarParallax : MonoBehaviour
{
    [SerializeField] private float speed = 0.02f;

    private Vector3 startPos;

    private void Start()
    {
        startPos = transform.position;
    }

    private void Update()
    {
        transform.position += Vector3.left * speed * Time.deltaTime;
    }
}