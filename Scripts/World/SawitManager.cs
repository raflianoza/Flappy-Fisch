using UnityEngine;

public class SawitManager : MonoBehaviour
{
    [Header("References")]
    public FishMovement fish;

    [Header("Forces")]
    public float normalFlopForce = 5f;
    public float boostedFlopForce = 8f;

    [Header("Boost Rules")]
    public float boostDuration = 2f;

    private bool inWater;
    private bool inSawit;
    private float boostTimer;

    void Awake()
    {
        if (fish == null) fish = GetComponent<FishMovement>();
        ApplyNormal();
    }

    void Update()
    {
        if (fish == null) return;

        // Kalau di air: boost batal + balik normal
        if (inWater)
        {
            boostTimer = 0f;
            ApplyNormal();
            return;
        }

        // Kalau lagi di sawit: boost batal + balik normal
        if (inSawit)
        {
            boostTimer = 0f;
            ApplyNormal();
            return;
        }

        // Boost aktif (hanya kalau tidak di air & tidak di sawit)
        if (boostTimer > 0f)
        {
            boostTimer -= Time.deltaTime;

            if (boostTimer <= 0f)
            {
                boostTimer = 0f;
                ApplyNormal();
            }
            else
            {
                ApplyBoost();
            }
        }
        else
        {
            // Pastikan kalau gak boost ya normal
            ApplyNormal();
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Water"))
        {
            inWater = true;
            boostTimer = 0f;
            ApplyNormal();
        }

        if (other.CompareTag("Sawit"))
        {
            inSawit = true;
            boostTimer = 0f;
            ApplyNormal();
        }
    }

    void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Water"))
            inWater = false;

        if (other.CompareTag("Sawit"))
        {
            inSawit = false;

            // Boost DIMULAI saat KELUAR dari SAWIT (kalau gak lagi di air)
            if (!inWater)
            {
                boostTimer = boostDuration;
                ApplyBoost();
            }
        }
    }

    void ApplyNormal()
    {
        if (fish != null) fish.flopForce = normalFlopForce;
    }

    void ApplyBoost()
    {
        if (fish != null) fish.flopForce = boostedFlopForce;
    }
}