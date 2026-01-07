using UnityEngine;

public class BoardCheckbox : MonoBehaviour
{
    [SerializeField] private GameObject tick;

    void Awake()
    {
        tick.SetActive(false);
    }

    public void SetChecked()
    {
        tick.SetActive(true);
    }
}
