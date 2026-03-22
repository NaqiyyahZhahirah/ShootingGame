using UnityEngine;

public class GameManager : MonoBehaviour
{
    [Header("Efek Kemenangan")]
    public ParticleSystem confettiEffect;
    public AudioSource victorySound;

    [Header("Settings")]
    public float delayEfek = 0.5f;

    private bool isWon = false;

    void Update()
    {
        if (!isWon)
        {
            CheckRemainingTargets();
        }
    }

    void CheckRemainingTargets()
    {
        GameObject[] targets = GameObject.FindGameObjectsWithTag("Target");

        if (targets.Length == 0)
        {
            isWon = true;
            Invoke("PlayVictory", delayEfek);
        }
    }

    void PlayVictory()
    {
        Debug.Log("SEMUA TARGET HANCUR! MENANG!");

        if (confettiEffect != null)
        {
            confettiEffect.Play();
        }

        if (victorySound != null)
        {
            victorySound.Play();
        }
    }
}