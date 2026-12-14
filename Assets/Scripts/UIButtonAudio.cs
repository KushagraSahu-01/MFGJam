
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class UIButtonAudio : MonoBehaviour, IPointerEnterHandler, IPointerClickHandler
{
    private Button button;

    private void Awake()
    {
        button = GetComponent<Button>();
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        if (button != null && !button.interactable)
            return;

        if (AudioManager.Instance != null)
            AudioManager.Instance.PlaySFX("ButtonHover");
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        if (button != null && !button.interactable)
            return;

        if (AudioManager.Instance != null)
            AudioManager.Instance.PlaySFX("ButtonClick");
    }
}
