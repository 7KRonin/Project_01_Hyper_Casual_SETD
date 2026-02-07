using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ObjectShake : MonoBehaviour
{
    private Vector3 initialPos;
    private bool isShaking = false;

    public void BeginShake(float duration, float magnitude)
    {
        StopAllCoroutines();
        StartCoroutine(DoShake(duration, magnitude));

    }

    public void StopShake()
    {
        StopAllCoroutines();
        transform.localPosition = initialPos;
        isShaking = false;
    }

    public void ResumeShake(float duration, float magnitude)
    {
        BeginShake(duration, magnitude);
    }


    private IEnumerator DoShake(float duration, float magnitude)
    {
        isShaking = true;
        initialPos = transform.localPosition;
        Debug.Log("<color=cyan>Meat Shake: Start!</color>");

        float elapsed = 0.0f;

        while (elapsed < duration)
        {
            float x = Random.Range(-1f, 1f) * magnitude;
            float y = Random.Range(-1f, 1f) * magnitude;

            transform.localPosition = initialPos + new Vector3(x, y, 0);

            elapsed += Time.deltaTime;
            yield return null;
        }

        transform.localPosition = initialPos;
        isShaking = false;
    }
}
