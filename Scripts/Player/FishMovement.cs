using UnityEngine;
using UnityEngine.UI;

public class FishMovement : MonoBehaviour
{
    [Header("Jump Settings")]
    public float minJumpForce = 6f;
    public float maxJumpForce = 20f;
    public float maxChargeTime = 0.8f;

    [Header("Special Air Jump")]
    public float specialThreshold = 15f;
    public float bonusAirJumpForce = 7f;

    [Header("Coyote Time")]
    public float coyoteTime = 0.15f;

    [Header("Chaos Rotation")]
    public float randomTorqueStrength = 4f;
    public float maxAngularVelocity = 300f;

    [Header("Ground Check")]
    public Transform groundCheck;
    public float groundRadius = 0.2f;
    public LayerMask groundLayer;

    [Header("UI")]
    public Image chargeBar;

    [Header("Auto Flop (Out of Water)")]
    public bool enableAutoFlop = true;
    public float flopInterval = 0.55f;          // seberapa sering flop
    public float flopForce = 4.5f;              // force flop kecil
    public float directionFlipInterval = 1.4f;  // bolak balik kiri/kanan
    public float flopUpBias = 1f;               // arah flop (y)
    public float flopSideBias = 1f;             // arah flop (x)

    [Header("Charge Stops Flop")]
    public bool stopSpinWhileCharging = true;   // biar keliatan “ngumpulin momentum”

    private Rigidbody2D rb;

    private bool isGrounded;
    private float coyoteTimer;

    private int facingDirection = 1;

    private bool isCharging;
    private float chargeTimer;

    private bool canBonusJump;
    private bool usedBonusJump;

    // Water state
    private bool inWater = true;
    private bool inSawit = false;

    // Auto flop timers
    private float flopTimer;
    private float flipTimer;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        CheckGround();

        // AUTO FLOP jalan duluan (biar kerasa “hidup”)
        HandleAutoFlop();

        // arah: boleh di tanah ATAU saat charging (biar bisa pilih arah pas charge)
        HandleDirectionInput();

        HandleChargeInput();
        UpdateChargeUI();
    }

    void FixedUpdate()
    {
        LimitAngularVelocity();
    }

    // -------------------------
    // GROUND CHECK + RESET
    // -------------------------
    void CheckGround()
    {
        bool overlap = Physics2D.OverlapCircle(
            groundCheck.position,
            groundRadius,
            groundLayer
        );

        // Grounded cuma kalau overlap DAN ikan tidak sedang naik
        // (angka 0.05f bisa kamu tweak)
        isGrounded = overlap && rb.linearVelocity.y <= 0.05f;

        if (isGrounded)
        {
            canBonusJump = false;
            usedBonusJump = false;
        }
    }

    // -------------------------
    // AUTO FLOP (DI LUAR AIR)
    // -------------------------
    void HandleAutoFlop()
    {
        if (!enableAutoFlop) return;

        // hanya kalau DI LUAR AIR
        if (inWater) return;

        // hanya di luar sawit
        if (inSawit) return;

        // kalau lagi charge, STOP flop + optionally stop spin
        if (isCharging)
        {
            if (stopSpinWhileCharging)
                rb.angularVelocity = 0f;
            return;
        }

        // flop cuma kalau bener-bener lagi "di tanah" (tidak sedang terbang)
        if (!isGrounded) return;
        if (Mathf.Abs(rb.linearVelocity.y) > 0.2f) return;

        // flip arah bolak-balik
        flipTimer += Time.deltaTime;
        if (flipTimer >= directionFlipInterval)
        {
            flipTimer = 0f;
            facingDirection *= -1;
            transform.rotation = (facingDirection == 1)
                ? Quaternion.Euler(0, 0, 0)
                : Quaternion.Euler(0, 0, 180);
        }

        flopTimer += Time.deltaTime;
        if (flopTimer < flopInterval) return;
        flopTimer = 0f;

        // flop kecil
        Vector2 dir = new Vector2(facingDirection * flopSideBias, flopUpBias).normalized;

        // jangan reset vel total (biar natural), tapi bikin y gak “nahan ke bawah”
        rb.linearVelocity = new Vector2(rb.linearVelocity.x, Mathf.Max(rb.linearVelocity.y, 0f));

        rb.AddForce(dir * flopForce, ForceMode2D.Impulse);
        rb.AddTorque(Random.Range(-randomTorqueStrength, randomTorqueStrength), ForceMode2D.Impulse);

        // buang coyote supaya gak “double”
        coyoteTimer = 0f;
    }

    // -------------------------
    // DIRECTION (DI DARAT ATAU SAAT CHARGE)
    // -------------------------
    void HandleDirectionInput()
    {
        if (!isGrounded && !isCharging) return;

        if (Input.GetKeyDown(KeyCode.D))
        {
            facingDirection = 1;
            transform.rotation = Quaternion.Euler(0, 0, 0);
        }

        if (Input.GetKeyDown(KeyCode.A))
        {
            facingDirection = -1;
            transform.rotation = Quaternion.Euler(0, 0, 180);
        }
    }

    // -------------------------
    // INPUT & CHARGE LOGIC
    // -------------------------
    void HandleChargeInput()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            // CUMA BOLEH START CHARGE KALAU GROUNDED
            if (isGrounded)
            {
                isCharging = true;
                chargeTimer = 0f;
            }
        }

        if (Input.GetKey(KeyCode.Space) && isCharging)
        {
            // charge cuma kalau masih grounded
            if (isGrounded)
            {
                chargeTimer += Time.deltaTime;
                chargeTimer = Mathf.Clamp(chargeTimer, 0, maxChargeTime);
            }
            else
            {
                // kalau tiba-tiba gak grounded saat nge-charge, batalin biar aman
                isCharging = false;
                chargeTimer = 0f;
            }

            if (stopSpinWhileCharging)
                rb.angularVelocity = 0f;
        }

        if (Input.GetKeyUp(KeyCode.Space) && isCharging)
        {
            // kalau lepas tapi udah gak grounded, jangan jump
            if (isGrounded)
                Jump();

            isCharging = false;
        }
    }

    // -------------------------
    // NORMAL JUMP
    // -------------------------
    void Jump()
    {
        float chargePercent = chargeTimer / maxChargeTime;
        float jumpForce = Mathf.Lerp(minJumpForce, maxJumpForce, chargePercent);

        rb.linearVelocity = Vector2.zero;

        Vector2 jumpDirection = new Vector2(facingDirection, 1f).normalized;
        rb.AddForce(jumpDirection * jumpForce, ForceMode2D.Impulse);

        rb.AddTorque(Random.Range(-randomTorqueStrength, randomTorqueStrength), ForceMode2D.Impulse);

        // Unlock bonus jump jika force besar
        if (jumpForce > specialThreshold)
        {
            canBonusJump = true;
        }

        coyoteTimer = 0f;
    }

    // -------------------------
    // BONUS AIR JUMP (1x)
    // -------------------------
    void AirBonusJump()
    {
        usedBonusJump = true;

        Vector2 jumpDirection = new Vector2(facingDirection, 1f).normalized;

        rb.linearVelocity = new Vector2(rb.linearVelocity.x, 0);
        rb.AddForce(jumpDirection * bonusAirJumpForce, ForceMode2D.Impulse);
    }

    // -------------------------
    // UI BAR
    // -------------------------
    void UpdateChargeUI()
    {
        if (chargeBar == null) return;

        if (isCharging)
            chargeBar.fillAmount = chargeTimer / maxChargeTime;
        else
            chargeBar.fillAmount = 0f;
    }

    // -------------------------
    // LIMIT CHAOS ROTATION
    // -------------------------
    void LimitAngularVelocity()
    {
        if (Mathf.Abs(rb.angularVelocity) > maxAngularVelocity)
        {
            rb.angularVelocity = Mathf.Sign(rb.angularVelocity) * maxAngularVelocity;
        }
    }

    // -------------------------
    // WATER DETECTION
    // -------------------------
    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Water"))
        {
            inWater = true;
            flopTimer = 0f;
            flipTimer = 0f;
        }

        if (other.CompareTag("Sawit"))
        {
            inSawit = true;
            flopTimer = 0f;
            flipTimer = 0f;
        }
    }

    void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Water"))
        {
            inWater = false;
            flopTimer = 0f;
            flipTimer = 0f;
        }

        if (other.CompareTag("Sawit"))
        {
            inSawit = false;
            flopTimer = 0f;
            flipTimer = 0f;
        }
    }

    void OnDrawGizmosSelected()
    {
        if (groundCheck == null) return;

        Gizmos.color = Color.green;
        Gizmos.DrawWireSphere(groundCheck.position, groundRadius);
    }
}