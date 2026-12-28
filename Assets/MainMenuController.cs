
using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenuController : MonoBehaviour
{
    public void PlayGame()
    {
        SceneManager.LoadScene("nivel1");
    }

    public void QuitGame()
    {
        Debug.Log("A sair do jogo...");
        Application.Quit();
    }
}
