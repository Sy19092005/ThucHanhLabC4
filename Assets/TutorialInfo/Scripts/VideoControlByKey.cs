using UnityEngine;
using UnityEngine.Video;

public class VideoControlByKey : MonoBehaviour
{
    public VideoPlayer videoPlayer;

    void Update()
    {
        // Play
        if (Input.GetKeyDown(KeyCode.V))
        {
            if (!videoPlayer.isPlaying)
            {
                videoPlayer.Play();
                Debug.Log("VIDEO PLAY");
            }
        }

        // Pause
        if (Input.GetKeyDown(KeyCode.P))
        {
            if (videoPlayer.isPlaying)
            {
                videoPlayer.Pause();
                Debug.Log("VIDEO PAUSE");
            }
        }

        // Stop
        if (Input.GetKeyDown(KeyCode.S))
        {
            videoPlayer.Stop();
            Debug.Log("VIDEO STOP");
        }
    }
}
