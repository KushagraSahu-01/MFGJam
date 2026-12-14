
using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class CardUI : MonoBehaviour
{
    [SerializeField] private Button cardButton;
    [SerializeField] private Animator cardAnimator;
    [SerializeField] private GameObject cardInfo;
    [SerializeField] private TMP_Text chanceText;
    [SerializeField] private TMP_Text payoutText;

    private float winChance;
    private float payout;
    private Action revealFinished;

    private void Awake()
    {
        cardButton.onClick.AddListener(OnCardClicked);
    }

    private void OnDestroy()
    {
        if (cardButton != null)
            cardButton.onClick.RemoveListener(OnCardClicked);
    }

    private void OnCardClicked()
    {
        if (GameManager.Instance != null)
            GameManager.Instance.SelectCard(this);
    }

    public void SetCard(float chance, float multiplier)
    {
        winChance = chance;
        payout = multiplier;

        chanceText.text = $"Win Chance\n{chance * 100f:0}%";
        payoutText.text = $"Payout\n{multiplier:0.00}x";

        ShowCardInfo();
        SetInteractable(false);
    }

    public float GetWinChance()
    {
        return winChance;
    }

    public float GetPayout()
    {
        return payout;
    }

    public void SetInteractable(bool value)
    {
        cardButton.interactable = value;
    }

    public void ShowCardInfo()
    {
        cardInfo.SetActive(true);
        chanceText.gameObject.SetActive(true);
        payoutText.gameObject.SetActive(true);
    }

    public void HideCardInfo()
    {
        cardInfo.SetActive(false);
        chanceText.gameObject.SetActive(false);
        payoutText.gameObject.SetActive(false);
    }

    public void Reveal(Action onFinished)
    {
        revealFinished = onFinished;

        SetInteractable(false);
        HideCardInfo();

        cardAnimator.ResetTrigger("Flip");
        cardAnimator.SetTrigger("Flip");
    }

    public void FinishFlip()
    {
        Action callback = revealFinished;
        revealFinished = null;
        callback?.Invoke();
    }
}
