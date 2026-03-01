using System.Collections;
using UnityEngine;
using UnityEngine.Tilemaps;

public class SawitPoolOpacity : MonoBehaviour
{
    [Header("Tilemap")]
    public Tilemap tilemap;                 // drag Tilemap sawit ke sini
    public TilemapRenderer tilemapRenderer; // opsional (auto detect)

    [Header("Opacity Settings")]
    [Range(0f, 1f)] public float normalAlpha = 1f;
    [Range(0f, 1f)] public float insideAlpha = 0.35f;
    public float fadeDuration = 0.2f;

    [Header("Trigger Filter")]
    public string playerTag = "Player";

    private Coroutine fadeCo;

    void Reset()
    {
        tilemap = GetComponent<Tilemap>();
        tilemapRenderer = GetComponent<TilemapRenderer>();
    }

    void Awake()
    {
        if (tilemap == null) tilemap = GetComponent<Tilemap>();
        if (tilemapRenderer == null) tilemapRenderer = GetComponent<TilemapRenderer>();

        SetAlpha(normalAlpha);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag(playerTag)) return;
        FadeTo(insideAlpha);
    }

    void OnTriggerExit2D(Collider2D other)
    {
        if (!other.CompareTag(playerTag)) return;
        FadeTo(normalAlpha);
    }

    void FadeTo(float targetAlpha)
    {
        if (tilemap == null) return;

        if (fadeCo != null) StopCoroutine(fadeCo);
        fadeCo = StartCoroutine(FadeRoutine(targetAlpha));
    }

    IEnumerator FadeRoutine(float targetAlpha)
    {
        float startAlpha = tilemap.color.a;
        float t = 0f;

        while (t < fadeDuration)
        {
            t += Time.deltaTime;
            float a = Mathf.Clamp01(t / fadeDuration);
            float newAlpha = Mathf.Lerp(startAlpha, targetAlpha, a);
            SetAlpha(newAlpha);
            yield return null;
        }

        SetAlpha(targetAlpha);
        fadeCo = null;
    }

    void SetAlpha(float a)
    {
        if (tilemap == null) return;
        Color c = tilemap.color;
        c.a = a;
        tilemap.color = c;
    }
}