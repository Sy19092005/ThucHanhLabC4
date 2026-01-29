using UnityEngine;
using UnityEngine.Video;
using UnityEngine.SceneManagement;

public class VideoEventController : MonoBehaviour
{
    public VideoPlayer videoPlayer;
    public GameObject endPanel;
    public string nextSceneName = "GameplayScene";

    void Start()
    {
        // Đăng ký event
        videoPlayer.prepareCompleted += OnVideoPrepared;
        videoPlayer.loopPointReached += OnVideoFinished;

        videoPlayer.Prepare();
    }

    void OnVideoPrepared(VideoPlayer vp)
    {
        Debug.Log("Video prepared");
        vp.Play();
    }

    void OnVideoFinished(VideoPlayer vp)
    {
        Debug.Log("Video finished");

        // CÁCH 1: Hiện UI
        if (endPanel != null)
            endPanel.SetActive(true);

        // CÁCH 2: Chuyển scene
        SceneManager.LoadScene(nextSceneName);
    }
}
