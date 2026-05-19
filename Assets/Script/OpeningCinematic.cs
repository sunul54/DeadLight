using System.Collections;
using UnityEngine;

public class OpeningCinematic : MonoBehaviour
{
    [Header("References")]
    public Transform car;                 // 자동차 오브젝트
    public Transform carDestination;      // 자동차 도착 위치
    public float carSpeed = 5f;           // 이동 속도

    public GameObject cinematicCam;       // 시네마틱 카메라
    public AudioSource engineSound;       // 엔진 소리

    [Header("Scene Settings")]
    public string nextSceneName = "MainScene";  // 다음으로 이동할 씬 이름
    public float waitAfterStop = 2f;            // 정지 후 대기 시간

    private bool sequenceStarted = false;

    void Start()
    {
        cinematicCam.SetActive(true);

        if (engineSound != null)
            engineSound.Play();

        StartCoroutine(PlayOpening());
    }

    IEnumerator PlayOpening()
    {
        sequenceStarted = true;

        // 자동차 이동
        while (Vector3.Distance(car.position, carDestination.position) > 0.5f)
        {
            car.position = Vector3.MoveTowards(car.position, carDestination.position, carSpeed * Time.deltaTime);
            yield return null;
        }

        // 정지 후 엔진음 끄기
        if (engineSound != null)
            engineSound.Stop();

        yield return new WaitForSeconds(waitAfterStop);

        // ⭐ 여기서 로딩 UI로 다음 씬 이동
        LoadingUIManager.Instance.LoadScene(nextSceneName);
    }
}
