using UnityEngine;

public class RestartClickable : MonoBehaviour
{
    [SerializeField] private bool onlyWhenGameOver = true;

    private void OnMouseDown()
    {
        // Solo funciona si hay GameManager
        if (GameManager.Instance == null) return;

        // Opcional: solo deja reiniciar si estás en GameOver
        if (onlyWhenGameOver && !GameManager.Instance.IsGameOver) return;

        GameManager.Instance.Restart();
    }
}
