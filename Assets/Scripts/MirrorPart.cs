using UnityEngine;
using UnityEngine.UI;

public class MirrorPart : MonoBehaviour
{
    private Image img;

    void Awake()
    {
        img = GetComponent<Image>();
        SetGrey();
        gameObject.SetActive(true);
    }

    public void SetGrey()
    {
        img.color = Color.gray;
    }

    public void ShowCorrect()
    {
        img.color = Color.green;
    }

    public void ShowWrong()
    {
        img.color = Color.red;
    }
}
