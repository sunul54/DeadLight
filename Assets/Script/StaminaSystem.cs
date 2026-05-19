using UnityEngine;
using UnityEngine.UI;

public class StaminaSystem : MonoBehaviour
{
    [Header("Stamina Settings")]
    public float maxStamina = 100f;
    public float drainPerSecond = 20f;
    public float recoverPerSecond = 15f;

    [Header("UI")]
    public Image staminaCircle;

    private float currentStamina;
    private bool exhausted = false; // ⭐ 탈진 상태

    void Start()
    {
        currentStamina = maxStamina;
        UpdateUI();
    }

    void Update()
    {
        RecoverStamina();
    }

    public void DrainStamina()
    {
        if (exhausted) return;

        currentStamina -= drainPerSecond * Time.deltaTime;

        if (currentStamina <= 0f)
        {
            currentStamina = 0f;
            exhausted = true; // ⭐ 0 되면 탈진
        }

        UpdateUI();
    }

    public void RecoverStamina()
    {
        if (currentStamina >= maxStamina)
        {
            currentStamina = maxStamina;
            exhausted = false; // ⭐ 100이 되면 달리기 재허용
            return;
        }

        currentStamina += recoverPerSecond * Time.deltaTime;
        currentStamina = Mathf.Clamp(currentStamina, 0f, maxStamina);
        UpdateUI();
    }

    public bool CanRun()
    {
        return !exhausted;
    }

    private void UpdateUI()
    {
        if (staminaCircle != null)
            staminaCircle.fillAmount = currentStamina / maxStamina;
    }
}
