using UnityEngine;
using UnityEngine.Video;

public class PlayVideoByKey : MonoBehaviour
{
    public VideoPlayer videoPlayer;

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.V))
        {
            if (!videoPlayer.isPlaying)
                videoPlayer.Play();
        }
    }
}
