using UnityEngine;

public class ActivePanel : MonoBehaviour
{
    public GameObject panel;

    public GameObject quitButton;

    public void panelActive()
    {
        if (panel.activeSelf == false)
        {
            panel.SetActive(true);
        }
        else if (panel.activeSelf == true)
        {
            panel.SetActive(false);
        }
    }
    
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape) && panel.activeSelf)
            panel.SetActive(false);
    }
}
