using UnityEngine;

public class MusicController : MonoBehaviour
{
    AudioSource audioSource;

    private void Awake()
    {
        int numbersOfMusicPlayers = FindObjectsByType<MusicController>(FindObjectsSortMode.None).Length;
        if (numbersOfMusicPlayers > 1)
        {
            Destroy(gameObject);
        }
        else
        {
            DontDestroyOnLoad(gameObject);
        }
    }

    private void Start()
    {
        audioSource = GetComponent<AudioSource>();
        PlayMusic();
    }

    void PlayMusic()
    {
        audioSource.Play();
    }
}
