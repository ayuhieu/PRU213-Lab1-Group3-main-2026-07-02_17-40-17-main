using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneController : MonoBehaviour
{
    public GameObject menuPanel;
    public GameObject huongDanPanel;


    public void PlayGame()
    {
        // Reset data giữa các scene khi bắt đầu game mới
        PlayerSpawnData.Reset();

        if (AudioManager.instance != null)
        {
            AudioManager.instance.PlayGameMusic();
        }

        SceneManager.LoadScene("game");
    }
    public void ShowHuongDan()
    {
        menuPanel.SetActive(false);
        huongDanPanel.SetActive(true);
    }

    public void CloseHuongDan()
    {
        huongDanPanel.SetActive(false);
        menuPanel.SetActive(true);
    }


    public void ReplayGame()
    {
        // Reset toàn bộ data (máu, spawn) để bắt đầu lại từ đầu
        PlayerSpawnData.Reset();

        if (AudioManager.instance != null)
        {
            AudioManager.instance.PlayGameMusic();
        }

        // FIX: Đổi "GameScene" → "game" cho khớp với tên file game.unity
        SceneManager.LoadScene("game");
    }

    public void BackToMenu()
    {
        if (AudioManager.instance != null)
        {
            AudioManager.instance.PlayMenuMusic();
        }

        SceneManager.LoadScene("MainMenu");
    }

    public void QuitGame()
    {
        Application.Quit();
    }
}