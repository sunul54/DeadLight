using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.EventSystems;
using TMPro;
using System.Collections;

public class PauseManager : MonoBehaviour
{
    public GameObject pauseUI;
    public GameObject darkPanel;
    public GameObject[] disableOnPause;

    [Header("TextMeshPro 버튼들")]
    public TextMeshProUGUI resumeText;
    public TextMeshProUGUI settingsText;
    public TextMeshProUGUI mainMenuText;

    [Header("로딩 UI")]
    public GameObject loadingUI;

    [Header("인벤토리 UI")]
    public GameObject inventoryUI;

    private bool isPaused = false;

    void Start()
    {
        AddButtonEvent(resumeText, ResumeGame);
        AddButtonEvent(settingsText, OpenSettings);
        AddButtonEvent(mainMenuText, GoToMainMenu);
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (inventoryUI != null && inventoryUI.activeSelf)
            {
                inventoryUI.SetActive(false);
                return;
            }

            if (isPaused) ResumeGame();
            else PauseGame();
        }
    }

    void AddButtonEvent(TextMeshProUGUI tmpText, System.Action action)
    {
        if (tmpText == null) return;

        var trigger = tmpText.gameObject.GetComponent<EventTrigger>();
        if (trigger == null)
            trigger = tmpText.gameObject.AddComponent<EventTrigger>();

        var entry = new EventTrigger.Entry
        {
            eventID = EventTriggerType.PointerClick
        };
        entry.callback.AddListener((data) => action());
        trigger.triggers.Add(entry);
    }

    public void PauseGame()
    {
        isPaused = true;
        Time.timeScale = 0f;

        darkPanel.SetActive(true);
        pauseUI.SetActive(true);

        Cursor.visible = true;
        Cursor.lockState = CursorLockMode.None;

        foreach (var obj in disableOnPause) if (obj != null) obj.SetActive(false);
    }

    public void ResumeGame()
    {
        isPaused = false;
        Time.timeScale = 1f;

        darkPanel.SetActive(false);
        pauseUI.SetActive(false);

        Cursor.visible = false;
        Cursor.lockState = CursorLockMode.Locked;

        foreach (var obj in disableOnPause) if (obj != null) obj.SetActive(true);
    }

    void OpenSettings()
    {
        Debug.Log("설정 메뉴는 나중에 추가됩니다!");
    }

    void GoToMainMenu()
    {
        Time.timeScale = 1f;

        if (loadingUI != null)
            loadingUI.SetActive(true);

        StartCoroutine(LoadMainMenu());
    }

    IEnumerator LoadMainMenu()
    {
        AsyncOperation op = SceneManager.LoadSceneAsync("Scene_MainMenu");
        op.allowSceneActivation = false;

        while (!op.isDone)
        {
            if (op.progress >= 0.9f)
                op.allowSceneActivation = true;

            yield return null;
        }
    }
}
