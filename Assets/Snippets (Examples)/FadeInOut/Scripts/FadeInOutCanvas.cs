using System;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class FadeInOutCanvas : MonoBehaviour
{
    // Singleton instance
    public static FadeInOutCanvas Instance { get; private set; }
    
    [Header("Curtain reference")]
    // Reference to the black curtain Image component
    [SerializeField] private Image blackCurtain;
    
    // Predefined wait time for fade steps
    private static readonly WaitForSecondsRealtime _fadeStepDelay = new WaitForSecondsRealtime(0.015f);

    // Config
    [Header("Config")]
    [SerializeField] private float fadeOutAlphaChangePerTick = 0.02f;
    [SerializeField] private float fadeInAlphaChangePerTick = 0.03f;
    [SerializeField] private bool fadeInOnStart = false;

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Debug.LogWarning("WARNING: Attempted creation of a second instance for FadeInOutCanvas Singleton.");
            Destroy(gameObject);
            return;
        }
        blackCurtain = GetComponentInChildren<Image>();
        if (fadeInOnStart)
        {
            blackCurtain.gameObject.SetActive(true);
            blackCurtain.enabled = true;
            SetCurtainAlpha(1f);
        }
        else
        {
            blackCurtain.enabled = false;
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
        if (blackCurtain == null)
        {
            Debug.LogWarning("Black curtain SpriteRenderer is null!");
            yield break;
        }

        yield return new WaitForSecondsRealtime(0.2f);

        blackCurtain.enabled = true;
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
        blackCurtain.enabled = false;
        yield break;
    }

    private IEnumerator FadeOutCoroutine()
    {
        if (blackCurtain == null)
        {
            Debug.LogWarning("Black curtain SpriteRenderer is null!");
            yield break;
        }

        blackCurtain.enabled = true;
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
        if (blackCurtain == null) return;

        Color curtainColor = blackCurtain.color;
        curtainColor.a = alpha;
        blackCurtain.color = curtainColor;
    }

}
