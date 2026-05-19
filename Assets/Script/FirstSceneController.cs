using UnityEngine;
using TMPro;

public class FirstSceneController : MonoBehaviour
{
    [Header("자동차 설정")]
    public Transform car;                  // 자동차 오브젝트
    public float carSpeed = 10f;           // 자동차 속도
    public Transform carDestination;       // 도착지점
    private bool carBroken = false;

    [Header("카메라 설정")]
    public GameObject cinematicCam;        // 멀리서 보는 카메라
    public GameObject playerCam;           // 1인칭 카메라

    [Header("플레이어 설정")]
    public GameObject player;              // 플레이어 오브젝트
    public PlayerController playerController; // 기존 통합형 플레이어 스크립트

    [Header("대사 UI")]
    public TextMeshProUGUI dialogueText;
    public string[] startDialogue;
    private int dialogueIndex = 0;

    private void Start() 
    {
        // 처음에는 1인칭 카메라 및 컨트롤 비활성화
        playerCam.SetActive(false);
        playerController.enabled = false;

        // 첫 대사 출력 (선택적으로 cinematic 중에도 메시지 가능)
        ShowDialogue(startDialogue[dialogueIndex]);
    }

    private void Update()
    {
        if (!carBroken)
        {
            MoveCar();
        }
        else
        {
            if (!playerController.enabled)
            {
                // 1인칭 카메라 활성화 + 플레이어 컨트롤러 켜기
                cinematicCam.SetActive(false);
                playerCam.SetActive(true);
                playerController.enabled = true;
            }

            // 대사 넘기기
            if (Input.GetKeyDown(KeyCode.Space))
            {
                NextDialogue();
            }
        }
    }

    void MoveCar()
    {
        if (car == null || carDestination == null) return;

        Vector3 dir = (carDestination.position - car.position).normalized;
        car.position += dir * carSpeed * Time.deltaTime;

        // 도착 근처에서 자동차 고장
        if (Vector3.Distance(car.position, carDestination.position) < 1f)
        {
            carBroken = true;
            ShowDialogue("차가 멈췄다… 마을 쪽으로 걸어가야겠다.");
        }
    }

    void ShowDialogue(string text)
    {
        if (dialogueText != null)
            dialogueText.text = text;
    }

    void NextDialogue()
    {
        dialogueIndex++;
        if (dialogueIndex < startDialogue.Length)
        {
            ShowDialogue(startDialogue[dialogueIndex]);
        }
        else
        {
            dialogueText.text = ""; // 모든 대사 종료
        }
    }
}
