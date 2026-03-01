using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class HealthSystem : MonoBehaviour
{
    [Header("Reference")]
    public OxygenSystem oxygenSystem;

    [Header("Health")]
    public int maxHealth = 3;
    public int currentHealth;

    [Tooltip("Tiap berapa detik health berkurang saat oxygen = 0")]
    public float oxygenDamageInterval = 1f;
    private float oxygenDamageTimer;

    [Header("Damage Cooldown (I-Frames)")]
    public float iFrameDuration = 0.5f;
    private float iFrameTimer;

    [Header("TMP UI")]
    public TextMeshProUGUI healthText;

    [Header("Hearts Image UI (drag Heart1..Heart3)")]
    public GameObject[] hearts;

    [Header("Lose Panel")]
    public GameObject losePanel;            // drag panel kalah ke sini
    public bool freezeTimeOnLose = true;
    public MonoBehaviour playerControl;     // drag FishMovement ke sini (optional)

    private bool isDead;

    AudioManager audioManager;

    private void Awake()
    {
        audioManager = GameObject.FindGameObjectWithTag("Audio")?.GetComponent<AudioManager>();
    }

    void Start()
    {
        currentHealth = maxHealth;
        UpdateUI();
        UpdateHearts();

        if (losePanel != null) losePanel.SetActive(false);
        Time.timeScale = 1f;
    }

    void Update()
    {
        if (isDead) return;

        if (iFrameTimer > 0f)
            iFrameTimer -= Time.deltaTime;

        if (oxygenSystem == null) return;

        if (oxygenSystem.currentOxygen > 0)
        {
            oxygenDamageTimer = 0f;
            return;
        }

        oxygenDamageTimer += Time.deltaTime;
        if (oxygenDamageTimer >= oxygenDamageInterval)
        {
            oxygenDamageTimer = 0f;
            TakeDamage(1);
            if (audioManager != null) audioManager.PlaySFX(audioManager.damage);
        }
    }

    public void TakeDamage(int amount)
    {
        if (isDead) return;
        if (amount <= 0) return;
        if (currentHealth <= 0) return;
        if (iFrameTimer > 0f) return;

        currentHealth -= amount;
        if (currentHealth < 0) currentHealth = 0;

        iFrameTimer = iFrameDuration;

        UpdateUI();
        UpdateHearts();

        if (currentHealth <= 0)
        {
            if (audioManager != null) audioManager.PlaySFX(audioManager.gameOver);
            ShowLose();
        }
    }

    void ShowLose()
    {
        isDead = true;

        if (losePanel != null) losePanel.SetActive(true);

        if (playerControl != null)
            playerControl.enabled = false;

        if (freezeTimeOnLose)
            Time.timeScale = 0f;
    }

    void UpdateUI()
    {
        if (healthText == null) return;
        healthText.text = new string('*', currentHealth);
    }

    void UpdateHearts()
    {
        if (hearts == null || hearts.Length == 0) return;

        currentHealth = Mathf.Clamp(currentHealth, 0, maxHealth);

        for (int i = 0; i < hearts.Length; i++)
        {
            if (hearts[i] == null) continue;
            hearts[i].SetActive(i < currentHealth);
        }
    }
}