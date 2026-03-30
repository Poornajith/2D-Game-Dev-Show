using UnityEngine;
using UnityEngine.Video;

public class VideoController : MonoBehaviour
{
    [SerializeField] private VideoPlayer videoPlayer;
    [SerializeField] private float bgMusicVolumeMin = 0.2f;
    [SerializeField] private float bgMusicVolumeMax = 0.4f;


    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            videoPlayer.Play();
            Debug.Log("Player entered video trigger area.");
                BGMusicController.Instance.setVolume(bgMusicVolumeMin);
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            videoPlayer.Pause();
            Debug.Log("Player exit video trigger area.");
            BGMusicController.Instance.setVolume(bgMusicVolumeMax);
        }
    }
}
