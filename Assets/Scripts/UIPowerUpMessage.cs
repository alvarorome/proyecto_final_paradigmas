using TMPro;
using UnityEngine;
using System.Collections;

public class UIPowerUpMessage : MonoBehaviour
{
    [SerializeField] private TextMeshPro text;
    [SerializeField] private float showTime = 2f;
    [SerializeField] private string defaultText = "POWER UP READY";

    private string _initialText;

    private void Awake()
    {
        // Guardamos el texto inicial real del TMP
        _initialText = string.IsNullOrEmpty(text.text)
            ? defaultText
            : text.text;

        text.text = _initialText;
    }

    private void OnEnable()
    {
        UIEvents.OnPowerUpActivated += Show;
    }

    private void OnDisable()
    {
        UIEvents.OnPowerUpActivated -= Show;
    }

    private void Show(PowerUpType type, float duration)
    {
        StopAllCoroutines();
        text.text = $"POWER UP: {type.ToString().ToUpper()}";
        gameObject.SetActive(true);
        StartCoroutine(Hide());
    }

    private IEnumerator Hide()
    {
        yield return new WaitForSeconds(showTime);

        // Restauramos texto inicial
        text.text = _initialText;
        gameObject.SetActive(true);
    }
}