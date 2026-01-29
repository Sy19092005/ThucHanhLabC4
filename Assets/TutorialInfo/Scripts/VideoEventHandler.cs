using UnityEngine;
using UnityEngine.Video;
using UnityEngine.SceneManagement;

public class VideoEventHandler : MonoBehaviour
{
    public VideoPlayer videoPlayer;
    public string nextSceneName;

    void Start()
    {
        videoPlayer.prepareCompleted += OnVideoPrepared;
        videoPlayer.loopPointReached += OnVideoFinished;

        videoPlayer.Prepare();
    }

    void OnVideoPrepared(VideoPlayer vp)
    {
        Debug.Log("VIDEO PREPARED");
        vp.Play();
    }

    void OnVideoFinished(VideoPlayer vp)
    {
        Debug.Log("VIDEO FINISHED");
        SceneManager.LoadScene(nextSceneName);
    }
}
