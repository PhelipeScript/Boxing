using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UIController : MonoBehaviour
{
    [Header("Player UI")]
    public TMP_Text playerNameText;
    public TMP_Text playerScoreText;
    public Image playerHealthBar;
    public Image playerStaminaBar;

    [Header("Bot UI")]
    public TMP_Text botNameText;
    public TMP_Text botScoreText;
    public Image botHealthBar;
    public Image botStaminaBar;

    [Header("Round Info")]
    public TMP_Text timerText;
    public TMP_Text roundText;
    public TMP_Text centerMessage;

    [Header("Configurações")]
    public float roundTime = 90f; // segundos
    private float currentTime;
    private bool isRunning = true;

    void Start()
    {
        currentTime = roundTime;
        roundText.text = "ROUND 1";
        timerText.text = FormatTime(currentTime);
        centerMessage.text = "FIGHT!";

        // Apenas visualmente inicial
        playerNameText.text = "PLAYER";
        botNameText.text = "AUTONOMOUS";
        playerScoreText.text = "0";
        botScoreText.text = "0";
    }

    void Update()
    {
        if (!isRunning) return;

        currentTime -= Time.deltaTime;
        if (currentTime < 0)
        {
            currentTime = 0;
            EndRound();
        }

        timerText.text = FormatTime(currentTime);
    }

    string FormatTime(float time)
    {
        int minutes = Mathf.FloorToInt(time / 60);
        int seconds = Mathf.FloorToInt(time % 60);
        return $"{minutes:00}:{seconds:00}";
    }

    void EndRound()
    {
        isRunning = false;
        centerMessage.text = "TIME OVER!";
    }

    IEnumerator AnimateHealth(Image bar, float target)
    {
        float start = bar.fillAmount;
        float t = 0f;
        while (t < 1f)
        {
            t += Time.deltaTime * 5f; // velocidade da animação
            bar.fillAmount = Mathf.Lerp(start, target, t);
            yield return null;
        }
    }

    public void SetPlayerHealth(float value)
    {
        StartCoroutine(AnimateHealth(playerHealthBar, Mathf.Clamp01(value)));
    }

    public void SetBotHealth(float value)
    {
        botHealthBar.fillAmount = Mathf.Clamp01(value);
    }

    public void SetPlayerStamina(float value)
    {
        playerStaminaBar.fillAmount = Mathf.Clamp01(value);
    }

    public void SetBotStamina(float value)
    {
        botStaminaBar.fillAmount = Mathf.Clamp01(value);
    }

    // 🔹 Mensagens do centro (ex: "KO!", "READY?")
    public void ShowMessage(string message, float duration = 1.5f)
    {
        centerMessage.text = message;
        CancelInvoke(nameof(ClearMessage));
        Invoke(nameof(ClearMessage), duration);
    }

    void ClearMessage()
    {
        centerMessage.text = "";
    }
}
