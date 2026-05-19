using UnityEngine;

public class SceneUIReset : MonoBehaviour
{
    void Awake()
    {
        // ⏱ 시간 정상화
        Time.timeScale = 1f;

        // 🖱 커서 정상화
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        // 🔊 오디오가 멈춰있다면 복구
        AudioListener.pause = false;
    }
}
