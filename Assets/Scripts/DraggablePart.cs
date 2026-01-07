using UnityEngine;
using UnityEngine.EventSystems;
using System.Collections;

public class DraggablePart : MonoBehaviour,
    IBeginDragHandler, IDragHandler, IEndDragHandler
{
    [Header("References")]
    public RectTransform correctSlot;
    public Transform visualCenter;
    public MirrorPart mirrorPart;
    public LevelManager levelManager;
    public DialogueManager dialogueManager;

    [Header("Part Info")]
    public LevelManager.BodyPartType partType;

    [Header("Timings")]
    public float returnDuration = 0.4f;
    public float wrongFeedbackTime = 0.6f;

    private RectTransform rect;
    private Canvas canvas;
    private Vector3 startWorldPos;
    private Vector3 grabOffset;

    void Start()
    {
        rect = GetComponent<RectTransform>();
        canvas = GetComponentInParent<Canvas>();
        startWorldPos = rect.position;
    }



    public void OnBeginDrag(PointerEventData eventData)
    {
        transform.SetAsLastSibling();
        grabOffset = rect.position - (Vector3)eventData.position;
    }

    public void OnDrag(PointerEventData eventData)
    {
        rect.position = (Vector3)eventData.position + grabOffset;
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        float dist = Vector2.Distance(
            visualCenter.position,
            correctSlot.position
        );


        if (dist > levelManager.snapDistance)
        {
            dialogueManager.ShowWrongMessage();
            AudioManager.Instance.PlayWrong();
            StartCoroutine(ReturnDirectly());
            return;
        }


        rect.SetParent(correctSlot, false);
        rect.anchoredPosition = Vector2.zero;

        bool isCorrect = dist <= levelManager.allowedDistance;

        if (isCorrect)
        {
            mirrorPart.ShowCorrect();
            dialogueManager.ShowCorrectMessage();
            AudioManager.Instance.PlayCorrect();

            StartCoroutine(PopEffect());
            enabled = false;
            levelManager.PartPlaced(partType);
        }
        else
        {
            mirrorPart.ShowWrong();
            dialogueManager.ShowWrongMessage();
            AudioManager.Instance.PlayWrong();

            StartCoroutine(WrongFlow());
        }
    }



    IEnumerator WrongFlow()
    {
        yield return new WaitForSeconds(wrongFeedbackTime);
        mirrorPart.SetGrey();
        yield return ReturnToStart();
    }

    IEnumerator ReturnDirectly()
    {
        yield return ReturnToStart();
    }

    IEnumerator ReturnToStart()
    {
        Vector3 start = rect.position;
        Vector3 end = startWorldPos;

        float t = 0f;
        while (t < 1f)
        {
            t += Time.deltaTime / returnDuration;
            rect.position = Vector3.Lerp(start, end, t);
            yield return null;
        }
    }

    IEnumerator PopEffect()
    {
        Vector3 original = rect.localScale;
        rect.localScale = original * 1.1f;
        yield return new WaitForSeconds(0.15f);
        rect.localScale = original;
    }
}
