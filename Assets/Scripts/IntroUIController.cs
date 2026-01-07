using UnityEngine;

public class IntroUIController : MonoBehaviour
{
    public GameObject volumeOnButton;
    public GameObject volumeOffButton;
    public SceneTransition sceneTransition;

    private void Start()
    {
        UpdateVolumeUI();
    }

    public void OnPlayButton()
    {
        sceneTransition.LoadScene("GameScene");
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
