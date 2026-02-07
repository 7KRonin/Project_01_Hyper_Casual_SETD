using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class UIManager : MonoBehaviour
{

    [Header("UI Refs")]
    public Slider cookBar;
    public TextMeshProUGUI scoreText;
    public TextMeshProUGUI feedbackText;


    [Header("Meat Shake")]
    public ObjectShake meatShake;


    [Header("Good Zone Colors")]
    public Image goodZoneImage;
    public Color goodZoneNormal = new Color(0.5f, 0.5f, 0.5f, 0.6f);
    public Color goodZoneActive = new Color(0f, 1f, 0f, 0.8f);


    [Header("Good Window UI")]
    public RectTransform cookBarBackground;
    public RectTransform goodZone;


    void Start()
    {
        if (goodZoneImage)
            goodZoneImage.color = goodZoneNormal;
    }


    public void SetCookProgress(float t01)
    {
        if (cookBar)
            cookBar.value = t01;
    }

    public void SetScore(int score, int combo)
    {
        if (scoreText)
            scoreText.text = $"Score: {score}\nCombo: {combo}";
    }

    public void ShowFeedback(string msg)
    {
        if (!feedbackText) return;

        feedbackText.text = msg;
        feedbackText.gameObject.SetActive(true);
        CancelInvoke(nameof(HideFeedback));
        Invoke(nameof(HideFeedback), 0.5f);
    }

    void HideFeedback()
    {
        if (feedbackText)
            feedbackText.gameObject.SetActive(false);
    }


    public void SetGoodWindow01(float start01, float end01)
    {
        if (!cookBarBackground || !goodZone) return;

        start01 = Mathf.Clamp01(start01);
        end01 = Mathf.Clamp01(end01);
        if (end01 < start01) (start01, end01) = (end01, start01);

        float width = cookBarBackground.rect.width;

        goodZone.anchorMin = new Vector2(0f, 0f);
        goodZone.anchorMax = new Vector2(1f, 1f);

        float left = start01 * width;
        float right = end01 * width;

        goodZone.offsetMin = new Vector2(left, goodZone.offsetMin.y);
        goodZone.offsetMax = new Vector2(-(width - right), goodZone.offsetMax.y);

        goodZone.gameObject.SetActive(true);
    }

    public void SetGoodZoneActive(bool active)
    {
        if (!goodZoneImage) return;

        goodZoneImage.color = active ? goodZoneActive : goodZoneNormal;
    }



    public void RestartLevel()
    {
        Time.timeScale = 1f;

        if (meatShake)
            meatShake.ResumeShake(999f, 0.1f);

        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}