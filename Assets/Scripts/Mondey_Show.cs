using System.Security;
using TMPro;
using UnityEngine;

public class StatTextDisplay : MonoBehaviour
{

    [SerializeField] TMP_Text targetText;

    void Update()
    {
        if (targetText != null)
        {
            if(PlayerData.Instance == null) targetText.text = "0";
            else targetText.text = PlayerData.Instance.wallet.money.ToString();
        }
    }

}