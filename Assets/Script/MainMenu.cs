using UnityEngine;
using UnityEngine.EventSystems;

public class MainMenu : MonoBehaviour, IPointerClickHandler
{
    public enum MenuType
    {
        StartGame,
        Settings,
        Quit
    }

    [Header("이 텍스트가 어떤 버튼인지 선택")]
    public MenuType menuType;

    [Header("게임 시작 시 불러올 씬 이름")]
    public string startSceneName = "Scene_start";

    public void OnPointerClick(PointerEventData eventData)
    {
        switch (menuType)
        {
            case MenuType.StartGame:
                Debug.Log("게임 시작!");
                LoadingUIManager.Instance.LoadScene(startSceneName);
                break;

            case MenuType.Settings:
                Debug.Log("설정 열기");
                // 설정 UI 열기 코드 추가하면 됨
                break;

            case MenuType.Quit:
                Debug.Log("게임 종료!");
#if UNITY_EDITOR
                UnityEditor.EditorApplication.isPlaying = false;
#else
                Application.Quit();
#endif
                break;
        }
    }
}
