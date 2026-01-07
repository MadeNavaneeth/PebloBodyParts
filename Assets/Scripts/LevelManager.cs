using UnityEngine;

public class LevelManager : MonoBehaviour
{
    [Header("Parts")]
    public int totalParts = 3;

    private int placedParts = 0;
    private bool levelCompleted = false;

    private bool headPlaced;
    private bool leftHandPlaced;
    private bool rightHandPlaced;

    [Header("Distance Rules")]
    public float snapDistance = 150f;
    public float allowedDistance = 80f;

    [Header("Timer & Completion")]
    public TimerManager timer;
    public CompletionPanel completionPanel;

    [Header("Board Checkboxes")]
    public BoardCheckbox headCheckbox;
    public BoardCheckbox leftHandCheckbox;
    public BoardCheckbox rightHandCheckbox;

    [Header("Star Rules (Seconds)")]
    public float threeStarTime = 25f;
    public float twoStarTime = 40f;

    public enum BodyPartType
    {
        Head,
        LeftHand,
        RightHand
    }

    void Start()
    {
        placedParts = 0;
        levelCompleted = false;

        headPlaced = false;
        leftHandPlaced = false;
        rightHandPlaced = false;

        if (completionPanel != null)
            completionPanel.gameObject.SetActive(false);
    }

    public void PartPlaced(BodyPartType partType)
    {
        if (levelCompleted) return;


        if (IsAlreadyPlaced(partType)) return;

        MarkPlaced(partType);
        placedParts++;

        if (placedParts >= totalParts)
        {
            CompleteLevel();
        }
    }

    bool IsAlreadyPlaced(BodyPartType partType)
    {
        switch (partType)
        {
            case BodyPartType.Head: return headPlaced;
            case BodyPartType.LeftHand: return leftHandPlaced;
            case BodyPartType.RightHand: return rightHandPlaced;
        }
        return false;
    }

    void MarkPlaced(BodyPartType partType)
    {
        switch (partType)
        {
            case BodyPartType.Head:
                headPlaced = true;
                if (headCheckbox != null) headCheckbox.SetChecked();
                break;

            case BodyPartType.LeftHand:
                leftHandPlaced = true;
                if (leftHandCheckbox != null) leftHandCheckbox.SetChecked();
                break;

            case BodyPartType.RightHand:
                rightHandPlaced = true;
                if (rightHandCheckbox != null) rightHandCheckbox.SetChecked();
                break;
        }
    }

    void CompleteLevel()
    {
        if (levelCompleted) return;
        levelCompleted = true;

        if (timer != null)
            timer.StopTimer();

        float elapsed = timer != null ? timer.ElapsedTime : 0f;
        int stars = CalculateStars(elapsed);

        if (completionPanel != null)
            completionPanel.Show(stars);

        if (AudioManager.Instance != null)
            AudioManager.Instance.PlayComplete();
    }

    int CalculateStars(float time)
    {
        if (time <= threeStarTime) return 3;
        if (time <= twoStarTime) return 2;
        return 1;
    }
}
