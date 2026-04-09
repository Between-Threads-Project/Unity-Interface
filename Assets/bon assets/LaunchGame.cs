using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;

public class LaunchGame : MonoBehaviour
{
    public TMP_Dropdown modeDropdown;

    public string AgentScene = "Agent";
    public string RemoteScene = "Remote";
    public string DoubleScene = "Double";

    public void Launch()
    {
        int selection = modeDropdown.value;

        if (selection == 1)
        {
            SceneManager.LoadScene(AgentScene);
        }
        else if (selection == 2)
        {
            SceneManager.LoadScene(RemoteScene);
        }
        else if (selection == 3)
        {
            SceneManager.LoadScene(DoubleScene);
        }
        else
        {
            Debug.Log("Please select a mode");
        }
    }
}