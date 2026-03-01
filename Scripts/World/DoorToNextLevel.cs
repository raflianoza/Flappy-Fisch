using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class DoorToNextLevel : MonoBehaviour
{
    [Header("Next Level")]
    public string nextSceneName;

    [Header("Zoom Cutscene")]
    public float zoomInSize = 2.5f;     // orthographic size target (lebih kecil = lebih zoom)
    public float zoomDuration = 0.6f;   // waktu zoom-in
    public float holdDuration = 0.2f;   // nahan bentar sebelum pindah scene

    [Header("Optional")]
    public bool disablePlayerControl = true; // matiin movement script sementara
    public MonoBehaviour playerControlScript; // drag FishMovement (atau controller kamu) di sini (optional)

    private bool triggered;

    void OnTriggerEnter2D(Collider2D other)
    {
        if (triggered) return;
        if (!other.CompareTag("Player")) return;

        triggered = true;
        StartCoroutine(ZoomThenLoad(other.gameObject));
    }

    IEnumerator ZoomThenLoad(GameObject player)
    {
        if (string.IsNullOrEmpty(nextSceneName))
        {
            Debug.LogError("DoorToNextLevel: nextSceneName kosong!");
            yield break;
        }

        Camera cam = Camera.main;
        if (cam == null)
        {
            Debug.LogError("DoorToNextLevel: Camera.main tidak ketemu!");
            SceneManager.LoadScene(nextSceneName);
            yield break;
        }

        if (!cam.orthographic)
        {
            Debug.LogWarning("DoorToNextLevel: Kamera kamu bukan Orthographic. 'zoomInSize' tidak kepake.");
            SceneManager.LoadScene(nextSceneName);
            yield break;
        }

        // Optional: disable control
        MonoBehaviour control = playerControlScript;
        if (control == null)
            control = player.GetComponent<MonoBehaviour>(); // fallback (tidak ideal)

        // Lebih aman: kalau kamu tau nama scriptnya, mending ganti baris di atas jadi:
        // var control = player.GetComponent<FishMovement>();

        if (disablePlayerControl)
        {
            // Kalau kamu drag langsung FishMovement ke field playerControlScript, ini yang kepake.
            if (playerControlScript != null) playerControlScript.enabled = false;
            else
            {
                // kalau gak diassign, kamu bisa manual matiin script di sini sesuai controller kamu:
                // var fm = player.GetComponent<FishMovement>();
                // if (fm != null) fm.enabled = false;
            }
        }

        float startSize = cam.orthographicSize;
        float t = 0f;

        while (t < zoomDuration)
        {
            t += Time.deltaTime;
            float a = Mathf.Clamp01(t / zoomDuration);
            cam.orthographicSize = Mathf.Lerp(startSize, zoomInSize, a);
            yield return null;
        }

        cam.orthographicSize = zoomInSize;

        yield return new WaitForSeconds(holdDuration);

        SceneManager.LoadScene(nextSceneName);
    }
}