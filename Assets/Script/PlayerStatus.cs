using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using System.Collections;

public class PlayerStatus : MonoBehaviour
{
    [Header("플레이어 HP")]
    public int maxHP = 3;
    public int currentHP;

    [Header("사망 연출 이미지")]
    public GameObject objectToEnable;

    [Header("사망 후 씬 이동 딜레이")]
    public float sceneMoveDelay = 2f; // ⭐ 몇 초 뒤 씬 이동할지

    [Header("이동할 씬")]
    public string deathSceneName;

    [Header("피 효과")]
    public Image bloodEffectImage;
    public float maxAlpha = 0.8f;

    [Header("사운드")]
    public AudioSource audioSource;
    public AudioClip hitSound;
    public AudioClip deathSound;

    [Header("체력 회복")]
    public float healDelay = 5f;
    public float healSpeed = 1f;

    private bool isDead = false;
    private float lastDamageTime = 0f;
    private float healAccumulator = 0f;

    void Start()
    {
        currentHP = maxHP;

        if (objectToEnable != null)
            objectToEnable.SetActive(false);

        if (bloodEffectImage != null)
        {
            Color c = bloodEffectImage.color;
            c.a = 0f;
            bloodEffectImage.color = c;
        }
    }

    void Update()
    {
        if (isDead) return;

        if (Time.time - lastDamageTime >= healDelay && currentHP < maxHP)
        {
            healAccumulator += healSpeed * Time.deltaTime;

            if (healAccumulator >= 1f)
            {
                int heal = Mathf.FloorToInt(healAccumulator);
                currentHP = Mathf.Min(currentHP + heal, maxHP);
                healAccumulator -= heal;
                UpdateBloodEffect();
            }
        }
    }

    public void TakeDamage()
    {
        if (isDead) return;

        currentHP = Mathf.Max(currentHP - 1, 0);
        lastDamageTime = Time.time;
        healAccumulator = 0f;

        UpdateBloodEffect();

        if (audioSource && hitSound)
            audioSource.PlayOneShot(hitSound);

        if (currentHP <= 0)
            Die();
    }

    void UpdateBloodEffect()
    {
        if (!bloodEffectImage) return;

        float alpha = maxAlpha * (1f - (float)currentHP / maxHP);
        Color c = bloodEffectImage.color;
        c.a = alpha;
        bloodEffectImage.color = c;
    }

    void Die()
    {
        if (isDead) return;
        isDead = true;

        Debug.Log("플레이어 사망");

        if (audioSource && deathSound)
            audioSource.PlayOneShot(deathSound);

        if (objectToEnable != null)
            objectToEnable.SetActive(true);

        StartCoroutine(WaitAndMoveScene());
    }

    IEnumerator WaitAndMoveScene()
    {
        yield return new WaitForSeconds(sceneMoveDelay);
        SceneManager.LoadScene(deathSceneName);
    }
}
