using TMPro;
using UnityEngine;

public class ResultScoreDisplay : MonoBehaviour
{
    [SerializeField] private TMP_Text finalScoreText;

    private void Start()
    {
        Debug.Log("Đã vào màn hình ResultScoreDisplay");

        // Phát nhạc Win khi vào màn hình kết quả
        if (AudioManager.instance != null)
        {
            Debug.Log("Đã gọi nhạc Win");
            AudioManager.instance.PlayWinMusic();
        }
        else
        {
            Debug.LogWarning("Không tìm thấy AudioManager để phát nhạc Win!");
        }

        int finalScore = PlayerPrefs.GetInt("FinalScore", 0);

        if (finalScoreText != null)
        {
            finalScoreText.text = "TỔNG ĐIỂM: " + finalScore;
        }
        else
        {
            Debug.LogWarning("Chưa gắn Final Score Text trong Inspector!");
        }
    }
}