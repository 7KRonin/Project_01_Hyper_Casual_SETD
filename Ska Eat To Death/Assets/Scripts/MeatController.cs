using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MeatController : MonoBehaviour
{
    public ParticleSystem meatSmokeParticle;
    public AudioSource grillSizzle;
    private bool isFlipped = false;
    public float GetRandomMeatDifficulty()
    {
        if (meatLibrary == null || meatLibrary.Count == 0) return 1.0f;

        int randomIndex = UnityEngine.Random.Range(0, meatLibrary.Count);
        MeatData selectedMeat = meatLibrary[randomIndex];

        if (spriteRenderer != null) spriteRenderer.sprite = selectedMeat.rawSprite;

        return selectedMeat.cookSpeed;
    }

    private int currentHits = 0;
    [System.Serializable]
    public class MeatData
    {
        public string meatName;
        public Sprite rawSprite;
        public Sprite goodSprite;
        public Sprite burntSprite;

        public float cookSpeed = 1.0f;

        public int requiredHits = 1;
    }

    public enum MeatState { Raw, Good, Burnt }

    [Header("Visuals")]
    public SpriteRenderer spriteRenderer;
    public List<MeatData> meatLibrary;
    private MeatData currentMeatData;

    [Header("Timing")]
    public float goodStart = 2f;
    public float goodEnd = 2.5f;
    public float burnTime = 4.1f;

    [Header("Difficulty")]
    public float cookSpeed = 0.5f;

    public MeatState State { get; private set; } = MeatState.Raw;
    public float CookTimer { get; private set; }

    public event Action OnBecameGood;
    public event Action OnBurnt;
    public event Action<bool> OnFlipJudged;


    bool becameGoodFired;

    public void ResetMeat(float speed, float newGoodStart, float newGoodEnd, float newBurnTime)
    {
        isFlipped = false;
        if (meatSmokeParticle != null) meatSmokeParticle.Stop();

        if (meatLibrary != null && meatLibrary.Count > 0)
        {
            int randomIndex = UnityEngine.Random.Range(0, meatLibrary.Count);
            currentMeatData = meatLibrary[randomIndex];
            if (spriteRenderer != null) spriteRenderer.sprite = currentMeatData.rawSprite;
            currentHits = 0;
            grillSizzle.Stop();
        }

        cookSpeed = Mathf.Min(speed, 2.5f);

        float fixedGoodDuration = 2.0f;

        goodStart = newGoodStart;
        goodEnd = goodStart + fixedGoodDuration;

        burnTime = goodEnd + 0.5f;

        CookTimer = 0f;
        State = MeatState.Raw;
        becameGoodFired = false;

        isFlipped = false;
        if (meatSmokeParticle != null) meatSmokeParticle.Stop();
    }
    public bool TryHit()
    {
        if (State == MeatState.Good)
        {
            currentHits++;
            Debug.Log($"Hit! {currentHits}/{currentMeatData.requiredHits}");

            if (currentHits >= currentMeatData.requiredHits)
            {
                return true;
            }
        }
        return false;
    }
    void UpdateSizzleSmoke()
    {
        if (meatSmokeParticle == null) return;

        if (State == MeatState.Good)
        {
            if (!meatSmokeParticle.isPlaying) meatSmokeParticle.Play();
        }
        else
        {
            if (meatSmokeParticle.isPlaying) meatSmokeParticle.Stop();
        }
    }

    private void Update()
    {

        float currentSpeed = (State == MeatState.Good) ? cookSpeed * 0.7f : cookSpeed;
        CookTimer += Time.deltaTime * currentSpeed;


        if (!becameGoodFired && CookTimer >= goodStart && CookTimer <= goodEnd)
        {
            becameGoodFired = true;
            State = MeatState.Good;

            if (spriteRenderer != null && currentMeatData != null)
                spriteRenderer.sprite = currentMeatData.goodSprite;

            OnBecameGood?.Invoke();
        }

        if (CookTimer >= burnTime && State != MeatState.Burnt)
        {
            State = MeatState.Burnt;

            if (spriteRenderer != null && currentMeatData != null)
                spriteRenderer.sprite = currentMeatData.burntSprite;

            OnBurnt?.Invoke();
        }

        UpdateSizzleSmoke();


        {
            if (currentMeatData == null || isFlipped) return;

            if (State != MeatState.Burnt && !grillSizzle.isPlaying)
            {
                grillSizzle.Play();
            }

            if (State == MeatState.Burnt && grillSizzle.isPlaying)
            {
                grillSizzle.Stop();
            }
        }
        if (currentMeatData == null || isFlipped) return;

        float progress = GetProgress01();

        if (currentMeatData == null || isFlipped) return;

        if (State == MeatState.Good)
        {
            if (!grillSizzle.isPlaying) grillSizzle.Play();

            grillSizzle.volume = 1.0f;
            grillSizzle.pitch = 1.1f;
        }
        else
        {
            grillSizzle.volume = Mathf.MoveTowards(grillSizzle.volume, 0.0f, Time.deltaTime * 2f);

            if (grillSizzle.volume <= 0)
            {
                grillSizzle.Stop();
            }
        }
    }


    public void Flip()
    {
        isFlipped = true;
        grillSizzle.Stop();
        if (meatSmokeParticle != null) meatSmokeParticle.Stop();
        bool success = (CookTimer >= goodStart && CookTimer <= goodEnd);
        OnFlipJudged?.Invoke(success);
    }

    public float GetProgress01()
    {
        return Mathf.Clamp01(CookTimer / burnTime);
    }




}