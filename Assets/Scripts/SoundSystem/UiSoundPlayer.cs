using GameAudio;
using UnityEngine;

public class UiSoundPlayer : MonoBehaviour
{
    [SerializeField] private SoundEffect clickSound;

    public void PlayButtonSound()
    {
        AudioManager.Instance.PlaySound(clickSound);
    }
}
