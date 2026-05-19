using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using System.Collections;

public class MoveToTargetAndFadeScene : MonoBehaviour
{
    [Header("Target Settings")]
    public Transform target;        // 이동할 위치 (빈 오브젝트)
    public float moveSpeed = 5f;    // 이동 속도
    public bool lookAtTarget = true; // 이동하면서 타겟 바라보기

    [Header("Fade Settings")]
    public Image fadeImage;         // Canvas 위 검은 Image, Alpha 0으로 시작
    public float fadeDuration = 2f;
    public string nextSceneName = "Scene_MainMenu"; // 전환할 씬 이름

    [Header("Audio Settings")]
    public AudioSource moveAudio;   // 이동 소리
    public bool loopAudio = true;   // 이동 중 반복 재생 여부

    private bool isMoving = false;

    void Start()
    {
        StartMoving();
    }

    void Update()
    {
        if (isMoving && target != null)
        {
            // 위치 이동
            transform.position = Vector3.MoveTowards(transform.position, target.position, moveSpeed * Time.deltaTime);

            // 타겟 바라보기
            if (lookAtTarget)
                transform.LookAt(target);

            // 이동 중 오디오 재생
            if (moveAudio != null && !moveAudio.isPlaying)
            {
                moveAudio.loop = loopAudio;
                moveAudio.Play();
            }

            // 도착 확인
            if (Vector3.Distance(transform.position, target.position) < 0.01f)
            {
                isMoving = false;
                StartCoroutine(FadeOutAudioAndScene());
            }
        }
    }

    private void StartMoving()
    {
        if (target != null)
            isMoving = true;
    }

    private IEnumerator FadeOutAudioAndScene()
    {
        if (fadeImage != null)
            fadeImage.gameObject.SetActive(true);

        float timer = 0f;
        Color color = fadeImage != null ? fadeImage.color : Color.black;
        float startVolume = moveAudio != null ? moveAudio.volume : 1f;

        while (timer < fadeDuration)
        {
            timer += Time.deltaTime;
            float t = timer / fadeDuration;

            // 화면 페이드 아웃
            if (fadeImage != null)
            {
                color.a = Mathf.Lerp(0f, 1f, t);
                fadeImage.color = color;
            }

            // 오디오 볼륨 감소
            if (moveAudio != null)
                moveAudio.volume = Mathf.Lerp(startVolume, 0f, t);

            yield return null;
        }

        // 최종적으로 오디오 정지
        if (moveAudio != null)
            moveAudio.Stop();

        SceneManager.LoadScene(nextSceneName);
    }
}
