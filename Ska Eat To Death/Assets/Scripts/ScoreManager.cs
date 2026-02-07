using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ScoreManager : MonoBehaviour
{
    public int Score { get; private set; }
    public int Combo { get; private set; }

    [Header("Scoring")]
    public int baseScore = 10;
    public int baseCombo = 2;

    [Header("Stage Clear")]
    public int targetScore = 50;
    public bool stageCleared = false;

    [Header("Refs")]
    public GameManager gameManager;

    public void ResetScore()
    {
        Score = 0;
        Combo = 0;
        stageCleared = false;
    }

    public int AddSuccessScore()
    {
        Combo++;
        int gained = baseScore + (Combo - 1) * baseCombo;
        Score += gained;

        CheckStageClear();

        return gained;
    }

    public void BreakCombo()
    {
        Combo = 0;
    }

    void CheckStageClear()
    {
        if (stageCleared) return;

        if (Score >= targetScore)
        {
            stageCleared = true;

            if (gameManager != null)
            {
                gameManager.GameWin();
            }
            else
            {
                Debug.LogWarning("ScoreManager: GameManager ยังไม่ได้ถูก assign ใน Inspector");
            }
        }
    }
}