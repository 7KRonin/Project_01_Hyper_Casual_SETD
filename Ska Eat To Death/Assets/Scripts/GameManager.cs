using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using static MeatController;

public class GameManager : MonoBehaviour
{
    [Header("Win / Lose UI")]
    public GameObject winPanel;
    public GameObject losePanel;

    bool gameEnded = false;

    [Header("Scenes")]
    public string titleSceneName = "title scene";

    [Header("UI")]
    public UIManager uiManager;

    [Header("Good Window")]
    [Range(0f, 1f)] public float goodWindowStart = 0.4f;
    [Range(0f, 1f)] public float goodWindowEnd = 0.6f;

    [Header("Refs")]
    public InputHandler input;
    public MeatController meat;
    public ScoreManager score;
    public UIManager ui;
    public ObjectShake meatShake;

    [Header("Difficulty Tuning")]
    public float startCookSpeed = 1.0f;
    public float speedIncreasePerWin = 0.08f;

    public Vector2 goodWindowStartRange = new Vector2(0.7f, 1.0f);
    public Vector2 goodWindowSizeRange = new Vector2(0.25f, 0.4f);
    public Vector2 burnExtraAfterGoodRange = new Vector2(0.35f, 0.6f);

    bool isGameOver;
    float currentCookSpeed;

    void Awake()
    {
        currentCookSpeed = startCookSpeed;

        if (score != null)
            score.gameManager = this;
    }

    void OnEnable()
    {
        if (input != null) input.OnTap += HandleTap;
        if (meat != null)
        {
            meat.OnBurnt += HandleBurnt;
            meat.OnFlipJudged += HandleFlipJudged;
        }
    }

    void OnDisable()
    {
        if (input != null) input.OnTap -= HandleTap;
        if (meat != null)
        {
            meat.OnBurnt -= HandleBurnt;
            meat.OnFlipJudged -= HandleFlipJudged;
        }
    }

    void Start()
    {
        StartGame();
    }

    void Update()
    {
        if (isGameOver) return;

        if (ui != null && meat != null && score != null)
        {
            ui.SetCookProgress(meat.GetProgress01());
            ui.SetScore(score.Score, score.Combo);
        }

        float t = meat.GetProgress01();
        bool inGoodZone = t >= goodWindowStart && t <= goodWindowEnd;

        if (uiManager != null)
            uiManager.SetGoodZoneActive(inGoodZone);
    }

    public void ContinueGame()
    {
        Time.timeScale = 1f;
        gameEnded = false;
        isGameOver = false;

        if (winPanel != null) winPanel.SetActive(false);
        if (losePanel != null) losePanel.SetActive(false);
    }

    public void RestartGame()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void ExitGame()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(titleSceneName);
    }

    public void StartGame()
    {
        isGameOver = false;
        gameEnded = false;
        currentCookSpeed = startCookSpeed;

        if (score != null) score.ResetScore();
        SpawnNextMeat();

        if (ui != null) ui.ShowFeedback("READY?");
    }

    void SpawnNextMeat()
    {
        if (meat == null || ui == null) return;

        float goodStart = Random.Range(goodWindowStartRange.x, goodWindowStartRange.y);
        float goodSize = Random.Range(goodWindowSizeRange.x, goodWindowSizeRange.y);
        float goodEnd = goodStart + goodSize;
        float burnTime = goodEnd + Random.Range(burnExtraAfterGoodRange.x, burnExtraAfterGoodRange.y);

        float meatTypeMultiplier = meat.GetRandomMeatDifficulty();
        float finalSpeed = currentCookSpeed * meatTypeMultiplier;

        meat.ResetMeat(finalSpeed, goodStart, goodEnd, burnTime);
        ui.SetGoodWindow01(goodStart / burnTime, goodEnd / burnTime);
    }

    void HandleTap()
    {
        if (isGameOver || gameEnded) return;
        if (meat == null) return;

        if (meat.State == MeatState.Good)
        {
            if (meatShake != null)
                meatShake.BeginShake(0.15f, 0.25f);

            meat.Flip();
        }
        else
        {
            score.BreakCombo();
   

            GameLose();
        }
    }

    void HandleFlipJudged(bool success)
    {
        if (!success)
        {
            score.BreakCombo();

            GameLose();
            return;
        }

        int gained = score.AddSuccessScore();

        if (ui != null)
            ui.ShowFeedback(score.Combo >= 3 ? $"PERFECT! +{gained}" : $"GOOD! +{gained}");

        currentCookSpeed += speedIncreasePerWin;
        StartCoroutine(NextRoundDelay());
    }

    IEnumerator NextRoundDelay()
    {
        yield return new WaitForSeconds(0.2f);
        SpawnNextMeat();
    }

    void HandleBurnt()
    {
        if (isGameOver || gameEnded) return;

        score.BreakCombo();
        GameLose(); 
    }

    public void GameWin()
    {
        if (gameEnded) return;
        gameEnded = true;
        isGameOver = true;

        Time.timeScale = 0f;
        if (winPanel != null) winPanel.SetActive(true);
    }

    public void GameLose()
    {
        if (gameEnded) return;
        gameEnded = true;
        isGameOver = true;

        Time.timeScale = 0f;
        if (losePanel != null) losePanel.SetActive(true);

        if (ui != null)
            ui.ShowFeedback("YOU LOSE!");
    }
}
