using UnityEngine;

public class Inventory : MonoBehaviour
{
    public GameObject container;
    void Update()
    {
        if(Input.GetKeyDown(KeyCode.T))
        {
            if(! container.activeSelf)
            {
                container.SetActive(true);
                Time.timeScale = 0;
            }
            else
            {
                ResumeButton();
            }

        }
    }
    public void ResumeButton()
    {
        container.SetActive(false);
        Time.timeScale = 1;
    }
}