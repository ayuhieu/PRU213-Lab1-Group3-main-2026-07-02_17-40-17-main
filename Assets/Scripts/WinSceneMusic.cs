using UnityEngine;

public class WinSceneMusic : MonoBehaviour
{
    private void Start()
    {
        if (AudioManager.instance != null)
        {
            Debug.Log("Đã vào WinScene và gọi nhạc Win");
            AudioManager.instance.PlayWinMusic();
        }
        else
        {
            Debug.LogWarning("Không tìm thấy AudioManager trong WinScene!");
        }
    }
}