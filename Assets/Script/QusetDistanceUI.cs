using UnityEngine;
using TMPro;

public class QuestDistanceUI : MonoBehaviour
{
    public Transform player;
    private Transform target;
    public TextMeshProUGUI distanceText;

    private void OnEnable()
    {
        QuestSystem.OnQuestTargetChanged += SetTarget;
    }

    private void OnDisable()
    {
        QuestSystem.OnQuestTargetChanged -= SetTarget;
    }

    void Update()
    {
        if (player == null || target == null || distanceText == null)
        {
            if (distanceText != null)
                distanceText.text = "";
            return;
        }

        float dist = Vector3.Distance(player.position, target.position);
        distanceText.text = $"목표까지 {Mathf.FloorToInt(dist)}m";
    }

    public void SetTarget(Transform newTarget)
    {
        target = newTarget;
    }
}
