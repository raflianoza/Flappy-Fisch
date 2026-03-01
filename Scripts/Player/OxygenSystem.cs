using UnityEngine;

public class OxygenSystem : MonoBehaviour
{
    [Header("Oxygen")]
    public int maxOxygen = 5;
    public int currentOxygen;

    [Header("Tick")]
    public float tickInterval = 1f;
    private float timer;

    [Header("State")]
    [SerializeField] private bool inWater = false;
    [SerializeField] private bool oxygenStuck = false; // <-- tambah ini

    [Header("Gills UI (drag 5 insang)")]
    public GameObject[] gills; // Insang1..Insang5 urut
    // AudioManager audioManager;

    // private void Awake()
    // {
    //     audioManager = GameObject.FindGameObjectWithTag("Audio").GetComponent<AudioManager>();
    // }

    void Start()
    {
        currentOxygen = maxOxygen;
        UpdateGills();
    }

    void Update()
    {
        // kalau lagi di sawit: oxygen freeze (stuck)
        if (oxygenStuck) return;

        timer += Time.deltaTime;
        if (timer < tickInterval) return;
        timer = 0f;

        if (inWater)
        {
            if (currentOxygen < maxOxygen) currentOxygen++;
        }
        else
        {
            if (currentOxygen > 0) currentOxygen--;
        }

        UpdateGills();

        if (currentOxygen <= 0)
        {
            Debug.Log("Player Died");
        }
    }

    void UpdateGills()
    {
        if (gills == null || gills.Length == 0) return;

        currentOxygen = Mathf.Clamp(currentOxygen, 0, maxOxygen);

        for (int i = 0; i < gills.Length; i++)
        {
            if (gills[i] == null) continue;
            gills[i].SetActive(i < currentOxygen);
            // audioManager.PlaySFX(audioManager.bubble);
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Water"))
        {
            inWater = true;
        }

        if (other.CompareTag("Sawit")) // <-- pastikan kolam sawit tag-nya "Sawit"
        {
            oxygenStuck = true;
            timer = 0f; // optional: reset timer biar gak “nyicil” tick pas keluar
        }

        UpdateGills();
    }

    void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Water"))
            inWater = false;

        if (other.CompareTag("Sawit"))
        {
            oxygenStuck = false;
            timer = 0f; // optional
        }
    }
}