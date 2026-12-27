using UnityEngine;
using UnityEngine.Video;
using UnityEngine.SceneManagement;

[RequireComponent(typeof(VideoPlayer))]
public class LoadSceneAfterVideo : MonoBehaviour
{
    [Tooltip("Exact name of the scene to load when the video ends")]
    public string nextSceneName = "EndCreditScene";

    private VideoPlayer videoPlayer;

    void Start()
    {
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        
        videoPlayer = GetComponent<VideoPlayer>();
        // Fires automatically when the video reaches its last frame
        videoPlayer.loopPointReached += OnVideoFinished;
    }

    private void OnVideoFinished(VideoPlayer vp)
    {
        SceneManager.LoadScene(nextSceneName);
    }

    private void OnDestroy()
    {
        if (videoPlayer != null)
        {
            videoPlayer.loopPointReached -= OnVideoFinished;
        }
    }
}