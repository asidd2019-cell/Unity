using UnityEngine;
using UnityEngine.SceneManagement;

public class StartGameUIController : MonoBehaviour
{
    public void PlayGame()
    {
        SceneManager.LoadScene("SampleScene");
    }

    public void ExitGame()
    {
        Application.Quit();
    }
}
