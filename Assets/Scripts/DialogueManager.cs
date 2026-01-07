using UnityEngine;
using TMPro;
using System.Collections;
using System.Collections.Generic;

public class DialogueManager : MonoBehaviour
{
    [Header("UI")]
    public TextMeshProUGUI messageText;
    public float typingSpeed = 0.03f;

    [Header("Dialogues")]
    [TextArea(2, 3)] public List<string> introMessages;
    [TextArea(2, 3)] public List<string> correctMessages;
    [TextArea(2, 3)] public List<string> wrongMessages;
    [TextArea(2, 3)] public List<string> completeMessages;

    Coroutine typingRoutine;

    void Start()
    {
        ShowIntroMessage();
    }



    public void ShowIntroMessage()
    {
        ShowRandom(introMessages);
    }

    public void ShowCorrectMessage()
    {
        ShowRandom(correctMessages);
    }

    public void ShowWrongMessage()
    {
        ShowRandom(wrongMessages);
    }

    public void ShowCompleteMessage()
    {
        ShowRandom(completeMessages);
    }



    void ShowRandom(List<string> messages)
    {
        if (messages == null || messages.Count == 0) return;

        string msg = messages[Random.Range(0, messages.Count)];
        StartTyping(msg);
    }

    void StartTyping(string msg)
    {
        if (typingRoutine != null)
            StopCoroutine(typingRoutine);

        typingRoutine = StartCoroutine(TypeText(msg));
    }

    IEnumerator TypeText(string msg)
    {
        messageText.text = "";

        foreach (char c in msg)
        {
            messageText.text += c;
            yield return new WaitForSeconds(typingSpeed);
        }
    }
}
