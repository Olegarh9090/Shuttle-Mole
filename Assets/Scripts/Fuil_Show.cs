using UnityEngine;
using UnityEngine.UI;

public class Fuil_Show : MonoBehaviour
{
    [SerializeField] Slider slider;

    void Update()
    {
        if (slider == null) return;

        float energy = PlayerData.Instance != null ? PlayerData.Instance.current_energy : 0;
        float max_energy = PlayerData.Instance != null ? PlayerData.Instance.result_max_energy : 100;

        slider.value = (float)energy / max_energy;
    }
}