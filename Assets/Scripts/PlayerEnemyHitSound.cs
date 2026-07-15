using UnityEngine;

public class PlayerEnemyHitSound : MonoBehaviour
{
    [Header("Sound Settings")]
    [Tooltip("Âm thanh phát khi Player va chạm với Enemy")]
    public AudioClip enemyHitSound;

    [Tooltip("Nguồn phát âm thanh")]
    public AudioSource audioSource;

    [Tooltip("Thời gian chờ giữa 2 lần phát âm thanh để tránh bị lặp quá nhanh")]
    public float soundCooldown = 0.5f;

    private float lastPlayTime = -999f;

    private void Start()
    {
        if (audioSource == null)
        {
            audioSource = GetComponent<AudioSource>();
        }

        if (audioSource == null)
        {
            audioSource = gameObject.AddComponent<AudioSource>();
        }

        audioSource.playOnAwake = false;
        audioSource.loop = false;
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Enemy"))
        {
            PlayEnemyHitSound();
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Enemy"))
        {
            PlayEnemyHitSound();
        }
    }

    private void PlayEnemyHitSound()
    {
        if (enemyHitSound == null || audioSource == null) return;

        if (Time.time - lastPlayTime < soundCooldown) return;

        lastPlayTime = Time.time;
        audioSource.PlayOneShot(enemyHitSound);
    }
}   