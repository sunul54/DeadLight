using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.SceneManagement;

public class BoatEnding : MonoBehaviour
{
    [Header("Reference")]
    public BoatRepair boatRepair;

    [Header("Ending Cutscene")]
    public PlayableDirector endingTimeline;

    private bool endingPlayed = false;

    void Start()
    {
        if (endingTimeline != null)
        {
            endingTimeline.stopped += OnTimelineFinished;
        }
    }

    public bool CanEscape()
    {
        if (boatRepair == null) return false;
        return boatRepair.repaired && !endingPlayed;
    }

    public void PlayEnding()
    {
        if (!CanEscape()) return;

        endingPlayed = true;

        if (endingTimeline != null)
        {
            endingTimeline.Play();
        }
        else
        {
            LoadNextScene();
        }

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        Debug.Log("¿£µù ÄÆ¾À ½ÃÀÛ");
    }

    private void OnTimelineFinished(PlayableDirector director)
    {
        LoadNextScene();
    }

    private void LoadNextScene()
    {
        SceneManager.LoadScene("Scene_MainMenu");
    }
}
