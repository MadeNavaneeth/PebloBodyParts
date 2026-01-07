using UnityEngine;

public class GameUIController : MonoBehaviour
{
    public GameObject volumeOnButton;
    public GameObject volumeOffButton;
    public SceneTransition sceneTransition;

    private void Start()
    {
        UpdateVolumeUI();
    }

    public void OnBackButton()
    {
        sceneTransition.LoadScene("IntroScene");
    }

    public void VolumeOn()
    {
        AudioManager.Instance.SetVolume(true);
        UpdateVolumeUI();
    }

    public void VolumeOff()
    {
        AudioManager.Instance.SetVolume(false);
        UpdateVolumeUI();
    }

    private void UpdateVolumeUI()
    {
        bool isOn = AudioManager.Instance.IsVolumeOn();

        volumeOnButton.SetActive(isOn);
        volumeOffButton.SetActive(!isOn);
    }
}
