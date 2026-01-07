using UnityEngine;
using TMPro;

public class TimerManager : MonoBehaviour
{
    public TextMeshProUGUI timerText;

    public float ElapsedTime { get; private set; }
    private bool running = false;

    void Start()
    {
        ElapsedTime = 0f;
        running = true;
        UpdateUI();
    }

    void Update()
    {
        if (!running) return;

        ElapsedTime += Time.deltaTime;
        UpdateUI();
    }

    void UpdateUI()
    {
        int seconds = Mathf.FloorToInt(ElapsedTime);
        timerText.text = seconds + " s";
    }

    public void StopTimer()
    {
        running = false;
    }
}
