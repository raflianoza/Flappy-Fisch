using System.Collections;
using UnityEngine;

public class WinningDoor : MonoBehaviour
{
    [Header("Panel to Show")]
    public GameObject panelToShow;   // drag panel UI kamu ke sini

    [Header("Zoom Cutscene")]
    public float zoomInSize = 2.5f;
    public float zoomDuration = 0.6f;
    public float holdDuration = 0.2f;

    [Header("Optional")]
    public bool disablePlayerControl = true;
    public MonoBehaviour playerControlScript; // drag FishMovement di sini (recommended)
    public bool freezeTimeWhenPanelShown = true;

    private bool triggered;

    void Start()
    {
        if (panelToShow != null) panelToShow.SetActive(false);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (triggered) return;
        if (!other.CompareTag("Player")) return;

        triggered = true;
        StartCoroutine(ZoomThenShowPanel(other.gameObject));
    }

    IEnumerator ZoomThenShowPanel(GameObject player)
    {
        Camera cam = Camera.main;
        if (cam == null)
        {
            Debug.LogError("DoorShowPanel: Camera.main tidak ketemu!");
            ShowPanel();
            yield break;
        }

        if (!cam.orthographic)
        {
            Debug.LogWarning("DoorShowPanel: Kamera bukan Orthographic. Zoom pakai orthographicSize gak berlaku.");
            ShowPanel();
            yield break;
        }

        if (disablePlayerControl && playerControlScript != null)
            playerControlScript.enabled = false;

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

        ShowPanel();
    }

    void ShowPanel()
    {
        if (panelToShow != null)
            panelToShow.SetActive(true);

        if (freezeTimeWhenPanelShown)
            Time.timeScale = 0f;
    }
}