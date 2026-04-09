using UnityEngine;
using UnityEngine.SceneManagement;
public class LaunchMenu : MonoBehaviour
{
    public string MenuScene = "Menu";

    public void Launch()
    {
        SceneManager.LoadScene(MenuScene);
    }
}
