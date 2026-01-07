using UnityEngine;
using System.Collections;

public class CompletionPanel : MonoBehaviour
{
    [Header("Stars")]
    public GameObject[] starOn;
    public GameObject[] starOff;

    [Header("Animation")]
    public float popScale = 1.3f;
    public float popDuration = 0.2f;
    public float delayBetweenStars = 0.25f;

    void Awake()
    {
        gameObject.SetActive(false);
    }

    public void Show(int earnedStars)
    {
        gameObject.SetActive(true);

        earnedStars = Mathf.Clamp(earnedStars, 1, 3);

        StopAllCoroutines();
        StartCoroutine(StarSequenceSafe(earnedStars));
    }

    IEnumerator StarSequenceSafe(int earnedStars)
    {

        int safeCount = Mathf.Min(
            starOn != null ? starOn.Length : 0,
            starOff != null ? starOff.Length : 0
        );

        if (safeCount == 0)
        {
            Debug.LogError("CompletionPanel: No stars assigned!");
            yield break;
        }


        for (int i = 0; i < safeCount; i++)
        {
            if (starOn[i] != null)
                starOn[i].SetActive(false);

            if (starOff[i] != null)
                starOff[i].SetActive(true);
        }

        int starsToShow = Mathf.Min(earnedStars, safeCount);


        for (int i = 0; i < starsToShow; i++)
        {
            if (starOff[i] != null)
                starOff[i].SetActive(false);

            if (starOn[i] != null)
            {
                starOn[i].SetActive(true);
                yield return StartCoroutine(PopStar(starOn[i]));
                AudioManager.Instance.PlayStarPop();
            }

            yield return new WaitForSeconds(delayBetweenStars);
        }
    }

    IEnumerator PopStar(GameObject star)
    {
        RectTransform rt = star.GetComponent<RectTransform>();
        if (rt == null) yield break;

        Vector3 original = rt.localScale;
        Vector3 target = original * popScale;

        float t = 0f;
        while (t < 1f)
        {
            t += Time.deltaTime / popDuration;
            rt.localScale = Vector3.Lerp(original, target, t);
            yield return null;
        }

        t = 0f;
        while (t < 1f)
        {
            t += Time.deltaTime / popDuration;
            rt.localScale = Vector3.Lerp(target, original, t);
            yield return null;
        }
    }
}
