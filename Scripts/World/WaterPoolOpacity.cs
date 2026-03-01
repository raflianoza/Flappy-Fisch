using System.Collections;
using UnityEngine;
using UnityEngine.Tilemaps;

[RequireComponent(typeof(Tilemap))]
[RequireComponent(typeof(BoxCollider2D))]
public class WaterPoolOpacity : MonoBehaviour
{
    [Header("Opacity")]
    [Range(0f, 1f)] public float alphaOutside = 1f;
    [Range(0f, 1f)] public float alphaInside  = 0.6f;
    public float fadeDuration = 0.25f;

    private Tilemap tilemap;
    private Coroutine fadeCo;

    void Awake()
    {
        tilemap = GetComponent<Tilemap>();

        // pastiin collider ini trigger
        var col = GetComponent<BoxCollider2D>();
        col.isTrigger = true;

        SetAlphaInstant(alphaOutside);
    }

    void SetAlphaInstant(float a)
    {
        var c = tilemap.color;
        c.a = a;
        tilemap.color = c;
    }

    void FadeTo(float targetAlpha)
    {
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
            float k = Mathf.Clamp01(t / fadeDuration);
            float a = Mathf.Lerp(startAlpha, targetAlpha, k);

            var c = tilemap.color;
            c.a = a;
            tilemap.color = c;

            yield return null;
        }

        SetAlphaInstant(targetAlpha);
        fadeCo = null;
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
            FadeTo(alphaInside);
    }

    void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
            FadeTo(alphaOutside);
    }
}