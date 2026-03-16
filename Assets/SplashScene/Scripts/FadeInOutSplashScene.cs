using System;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class FadeInOutSplashScene : MonoBehaviour
{
    // Predefined wait time for fade steps
    private static readonly WaitForSecondsRealtime _fadeStepDelay = new WaitForSecondsRealtime(0.015f);

    [Header("Curtain reference")]
    // Reference to the black curtain Image component
    [SerializeField] private Image colorCurtain;
    
    // Config
    [Header("Config")]
    [SerializeField] private float fadeOutAlphaChangePerTick = 0.02f;
    [SerializeField] private float fadeInAlphaChangePerTick = 0.03f;
    [SerializeField] private bool fadeInOnStart = false;

    void Awake()
    {
        if (fadeInOnStart)
        {
            colorCurtain.gameObject.SetActive(true);
            colorCurtain.enabled = true;
            SetCurtainAlpha(1f);
        }
        else
        {
            colorCurtain.enabled = false;
        }
    }

    void Start()
    {
        if (fadeInOnStart)
        {
            FadeIn();
        }
    }

    public void FadeOutWithCallback(Action callback)
    {
        StartCoroutine(FadeOutAndSwitchScene(callback));
    }

    private IEnumerator FadeOutAndSwitchScene(Action callback)
    {
        yield return StartCoroutine(FadeOutCoroutine());
        callback();
        yield break;
    }

    public void FadeIn()
    {
        StartCoroutine(FadeInCoroutine());
    }

    public void FadeOut()
    {
        StartCoroutine(FadeOutCoroutine());
    }

    private IEnumerator FadeInCoroutine()
    {
        if (colorCurtain == null)
        {
            Debug.LogWarning("Black curtain SpriteRenderer is null!");
            yield break;
        }

        yield return new WaitForSecondsRealtime(0.2f);

        colorCurtain.enabled = true;
        float curtainAlpha = 1f;
        SetCurtainAlpha(curtainAlpha);
        while (curtainAlpha > 0f)
        {
            curtainAlpha -= fadeInAlphaChangePerTick;
            if (curtainAlpha < 0.15f)
            {
                curtainAlpha -= fadeInAlphaChangePerTick * 2;
            }
            SetCurtainAlpha(curtainAlpha);
            yield return _fadeStepDelay;
        }
        colorCurtain.enabled = false;
        yield break;
    }

    private IEnumerator FadeOutCoroutine()
    {
        if (colorCurtain == null)
        {
            Debug.LogWarning("Black curtain SpriteRenderer is null!");
            yield break;
        }

        colorCurtain.enabled = true;
        float curtainAlpha = 0f;
        SetCurtainAlpha(curtainAlpha);
        while (curtainAlpha < 1f)
        {
            curtainAlpha += fadeOutAlphaChangePerTick;
            SetCurtainAlpha(curtainAlpha);
            yield return _fadeStepDelay;
        }
        yield break;
    }

    private void SetCurtainAlpha(float alpha)
    {
        if (colorCurtain == null) return;

        Color curtainColor = colorCurtain.color;
        curtainColor.a = alpha;
        colorCurtain.color = curtainColor;
    }


}
