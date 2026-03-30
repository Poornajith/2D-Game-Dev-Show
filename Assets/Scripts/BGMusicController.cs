using UnityEngine;

public class BGMusicController : MonoBehaviour
{
    public static BGMusicController Instance { get; private set; }
    [SerializeField] private AudioSource musicSource;

    private void Awake()
    {
        Instance = this;
    }
    public void setVolume(float volume)
    {
         musicSource.volume = volume;
    }
}
