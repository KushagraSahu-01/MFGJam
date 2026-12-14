
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    [Header("Cards")]
    [SerializeField] private CardUI[] cards;

    [Header("Game UI")]
    [SerializeField] private GameObject gameUIPanel;
    [SerializeField] private TMP_Text timerText;
    [SerializeField] private TMP_Text cashText;
    [SerializeField] private TMP_Text multiplierText;

    [Header("Game Over UI")]
    [SerializeField] private GameObject gameOverPanel;
    [SerializeField] private TMP_Text finalCashText;
    [SerializeField] private TMP_Text finalMultiplierText;
    [SerializeField] private TMP_Text bestCashText;
    [SerializeField] private TMP_Text maxMultiplierText;

    [Header("Game Settings")]
    [SerializeField] private float gameDuration = 60f;
    [SerializeField] private float startingCash = 11f;

    [Header("Animation Settings")]
    [SerializeField] private float countDuration = 0.45f;
    [SerializeField] private float popScale = 1.2f;

    [Header("Cash Colors")]
    [SerializeField] private Color cashIncreaseColor = Color.yellow;
    [SerializeField] private Color cashDecreaseColor = Color.red;

    [Header("Multiplier Colors")]
    [SerializeField] private Color multiplierIncreaseColor = Color.green;
    [SerializeField] private Color multiplierDecreaseColor = Color.red;

    private float timeLeft;
    private float cash;
    private float currentMultiplier = 1f;
    private float maxMultiplier = 1f;

    private bool timerStarted;
    private bool gameOver;
    private bool resolvingCard;
    private bool lastRoundWon;

    private int cardsFinished;

    private Vector3 cashOriginalScale;
    private Vector3 multiplierOriginalScale;

    private Color cashOriginalColor;
    private Color multiplierOriginalColor;

    private Coroutine cashAnimation;
    private Coroutine multiplierAnimation;

    private void Awake()
    {
        Instance = this;
    }

    private void Start()
    {
        timeLeft = gameDuration;
        cash = startingCash;
        currentMultiplier = 1f;
        maxMultiplier = 1f;

        timerStarted = false;
        gameOver = false;
        resolvingCard = false;

        gameUIPanel.SetActive(true);
        gameOverPanel.SetActive(false);

        cashOriginalScale = cashText.transform.localScale;
        multiplierOriginalScale = multiplierText.transform.localScale;

        cashOriginalColor = cashText.color;
        multiplierOriginalColor = multiplierText.color;

        cashText.text = $"Cash: ${cash:0.00}";
        multiplierText.text = $"Multiplier: x{currentMultiplier:0.00}";

        if (AudioManager.Instance != null)
            AudioManager.Instance.PlayIdleLoop();

        GenerateCards();
        RevealInitialCards();
        UpdateTimerUI();
    }

    private void Update()
    {
        if (!timerStarted || gameOver)
            return;

        timeLeft -= Time.deltaTime;
        timeLeft = Mathf.Max(0f, timeLeft);

        UpdateTimerUI();

        if (timeLeft <= 0f && !resolvingCard)
            EndGame();
    }

    private void RevealInitialCards()
    {
        resolvingCard = true;
        cardsFinished = 0;

        foreach (CardUI card in cards)
        {
            card.SetInteractable(false);
            card.Reveal(OnInitialCardFinished);
        }
    }

    private void OnInitialCardFinished()
    {
        cardsFinished++;

        if (cardsFinished < cards.Length)
            return;

        resolvingCard = false;

        foreach (CardUI card in cards)
        {
            card.ShowCardInfo();
            card.SetInteractable(true);
        }
    }

    public void SelectCard(CardUI selectedCard)
    {
        if (gameOver || resolvingCard || timeLeft <= 0f)
            return;

        float selectedChance = selectedCard.GetWinChance();
        float selectedPayout = selectedCard.GetPayout();

        if (!timerStarted)
        {
            timerStarted = true;

            if (AudioManager.Instance != null)
            {
                AudioManager.Instance.PlaySFX("TimerStart");
                AudioManager.Instance.PlayGameplaySequence();
            }
        }

        resolvingCard = true;
        cardsFinished = 0;

        foreach (CardUI card in cards)
        {
            card.SetInteractable(false);
            card.HideCardInfo();
        }

        float oldCash = cash;
        float oldMultiplier = currentMultiplier;

        lastRoundWon = Random.value < selectedChance;

        if (lastRoundWon)
        {
            cash += oldMultiplier * selectedPayout;
            currentMultiplier *= selectedPayout;

            if (currentMultiplier > maxMultiplier)
                maxMultiplier = currentMultiplier;
        }
        else
        {
            currentMultiplier = 1f;
        }

        AnimateCash(oldCash, cash);
        AnimateMultiplier(oldMultiplier, currentMultiplier, lastRoundWon);

        foreach (CardUI card in cards)
            card.Reveal(OnCardFinished);

        if (AudioManager.Instance != null)
            AudioManager.Instance.PlaySFX("CardFlip");
    }

    private void OnCardFinished()
    {
        cardsFinished++;

        if (cardsFinished < cards.Length)
            return;

        resolvingCard = false;

        if (AudioManager.Instance != null)
            AudioManager.Instance.PlaySFX(lastRoundWon ? "Win" : "Lose");

        if (timeLeft <= 0f)
        {
            EndGame();
            return;
        }

        GenerateCards();

        foreach (CardUI card in cards)
            card.SetInteractable(true);
    }

    private void GenerateCards()
    {
        float[] chances =
        {
            Random.Range(0.88f, 0.97f),
            Random.Range(0.70f, 0.83f),
            Random.Range(0.50f, 0.65f)
        };

        float[] payouts =
        {
            Random.Range(1.08f, 1.21f),
            Random.Range(1.30f, 1.66f),
            Random.Range(1.80f, 2.51f)
        };

        for (int i = 0; i < cards.Length; i++)
        {
            int randomIndex = Random.Range(i, cards.Length);

            float tempChance = chances[i];
            chances[i] = chances[randomIndex];
            chances[randomIndex] = tempChance;

            float tempPayout = payouts[i];
            payouts[i] = payouts[randomIndex];
            payouts[randomIndex] = tempPayout;
        }

        for (int i = 0; i < cards.Length; i++)
            cards[i].SetCard(chances[i], payouts[i]);
    }

    private void AnimateCash(float from, float to)
    {
        if (cashAnimation != null)
            StopCoroutine(cashAnimation);

        cashAnimation = StartCoroutine(AnimateText(
            cashText, from, to,
            to >= from ? cashIncreaseColor : cashDecreaseColor,
            cashOriginalColor, cashOriginalScale
        ));
    }

    private void AnimateMultiplier(float from, float to, bool won)
    {
        if (multiplierAnimation != null)
            StopCoroutine(multiplierAnimation);

        multiplierAnimation = StartCoroutine(AnimateText(
            multiplierText, from, to,
            won ? multiplierIncreaseColor : multiplierDecreaseColor,
            multiplierOriginalColor, multiplierOriginalScale
        ));
    }

    private IEnumerator AnimateText(
        TMP_Text text,
        float from,
        float to,
        Color flashColor,
        Color originalColor,
        Vector3 originalScale)
    {
        float elapsed = 0f;
        text.color = flashColor;

        while (elapsed < countDuration)
        {
            elapsed += Time.deltaTime;

            float progress = Mathf.Clamp01(elapsed / countDuration);
            float smoothProgress = progress * progress * (3f - 2f * progress);

            float value = Mathf.Lerp(from, to, smoothProgress);

            text.text = text == cashText
                ? $"Cash: ${value:0.00}"
                : $"Multiplier: x{value:0.00}";

            float pop = 1f + (popScale - 1f) * Mathf.Sin(progress * Mathf.PI);

            text.transform.localScale = originalScale * pop;
            text.color = Color.Lerp(flashColor, originalColor, smoothProgress);

            yield return null;
        }

        text.text = text == cashText
            ? $"Cash: ${to:0.00}"
            : $"Multiplier: x{to:0.00}";

        text.color = originalColor;
        text.transform.localScale = originalScale;
    }

    private void UpdateTimerUI()
    {
        timerText.text = $"Time Left: {Mathf.CeilToInt(timeLeft)}";
    }

    private void EndGame()
    {
        if (gameOver)
            return;

        gameOver = true;

        float bestCash = PlayerPrefs.GetFloat("BestCash", startingCash);
        float bestMultiplier = PlayerPrefs.GetFloat("BestMultiplier", 1f);

        if (cash > bestCash)
            bestCash = cash;

        if (maxMultiplier > bestMultiplier)
            bestMultiplier = maxMultiplier;

        PlayerPrefs.SetFloat("FinalCash", cash);
        PlayerPrefs.SetFloat("FinalMultiplier", currentMultiplier);
        PlayerPrefs.SetFloat("MaxMultiplier", maxMultiplier);
        PlayerPrefs.SetFloat("BestCash", bestCash);
        PlayerPrefs.SetFloat("BestMultiplier", bestMultiplier);
        PlayerPrefs.Save();

        finalCashText.text = $"Cash Accumulated: ${cash:0.00}";
        finalMultiplierText.text = $"Multiplier Reached: x{currentMultiplier:0.00}";
        bestCashText.text = $"Max Cash Accumulated: ${bestCash:0.00}";
        maxMultiplierText.text = $"Max Multiplier Reached: x{maxMultiplier:0.00}";

        gameUIPanel.SetActive(false);
        gameOverPanel.SetActive(true);

        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.PlaySFX("TimerEnd");
            AudioManager.Instance.PlaySFX("GameOver");
            AudioManager.Instance.PlayLoseSequence();
        }
    }

    public void Retry()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}
