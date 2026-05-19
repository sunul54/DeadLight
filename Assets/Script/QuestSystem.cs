using UnityEngine;
using TMPro;

public enum QuestType
{
    GoToLocation,
    CollectItem
}

[System.Serializable]
public class Quest
{
    public string questName;
    public string description;
    public QuestType questType;
    public bool isCompleted;
    public string targetName;
    public Transform targetTransform;
    public int targetCount = 1;
    public int currentCount = 0;

    public void AddProgress(int amount = 1)
    {
        currentCount += amount;
        if (currentCount >= targetCount)
            isCompleted = true;
    }
}

public class QuestSystem : MonoBehaviour
{
    // ===============================
    // 이벤트 정의
    // ===============================
    public static event System.Action<Transform> OnQuestTargetChanged;

    [Header("Player")]
    public Transform player;

    [Header("Quest Settings")]
    public Quest[] quests;
    private int currentQuestIndex = 0;

    [Header("UI")]
    public TextMeshProUGUI questText;
    public TextMeshProUGUI distanceText;

    private Quest CurrentQuest =>
        (currentQuestIndex < quests.Length) ? quests[currentQuestIndex] : null;

    public bool IsQuestCleared(int index)
    {
        if (index < 0 || index >= quests.Length)
            return false;

        return quests[index].isCompleted;
    }
    private void Start()
    {
        if (distanceText != null)
            distanceText.gameObject.SetActive(false);

        UpdateQuestUI();
    }

    private void Update()
    {
        if (CurrentQuest != null &&
            CurrentQuest.questType == QuestType.GoToLocation &&
            CurrentQuest.targetTransform != null)
        {
            UpdateDistanceUI();
        }

        if (CurrentQuest != null && CurrentQuest.isCompleted)
        {
            NextQuestProgress();
        }
    }

    private void NextQuestProgress()
    {
        currentQuestIndex++;
        UpdateQuestUI();
    }

    public void ProgressQuest(string target)
    {
        if (CurrentQuest == null || CurrentQuest.isCompleted) return;

        if (CurrentQuest.targetName == target)
            CurrentQuest.AddProgress(1);

        UpdateQuestUI();
    }

    private void UpdateDistanceUI()
    {
        if (CurrentQuest == null ||
            CurrentQuest.questType != QuestType.GoToLocation ||
            CurrentQuest.targetTransform == null ||
            distanceText == null) return;

        float dist = Vector3.Distance(
            player.position,
            CurrentQuest.targetTransform.position
        );

        distanceText.text = $"목표까지 거리: {dist:F1}m";
    }

    private void UpdateQuestUI()
    {
        if (questText == null) return;

        string uiText = "";

        if (CurrentQuest != null)
        {
            uiText += $"현재 퀘스트: {CurrentQuest.questName}\n{CurrentQuest.description}\n";

            if (CurrentQuest.questType == QuestType.GoToLocation)
            {
                if (distanceText != null)
                    distanceText.gameObject.SetActive(true);

                // ===============================
                // 목표 변경 이벤트 호출
                // ===============================
                OnQuestTargetChanged?.Invoke(CurrentQuest.targetTransform);
            }
            else
            {
                if (distanceText != null)
                    distanceText.gameObject.SetActive(false);

                uiText += $"진행: {CurrentQuest.currentCount}/{CurrentQuest.targetCount}\n";
            }
        }
        else
        {
            uiText = "모든 퀘스트 완료!";
            if (distanceText != null)
                distanceText.gameObject.SetActive(false);
        }

        questText.text = uiText;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (CurrentQuest == null || CurrentQuest.isCompleted) return;

        if (CurrentQuest.questType == QuestType.GoToLocation &&
            other.gameObject == CurrentQuest.targetTransform.gameObject)
        {
            ProgressQuest(CurrentQuest.targetName);
        }
    }
}
