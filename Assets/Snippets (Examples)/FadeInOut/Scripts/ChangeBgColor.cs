using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(RawImage))]
public class ChangeBgColor : MonoBehaviour
{

    private RawImage bgImage;

    void Awake()
    {
        bgImage = GetComponent<RawImage>();
    }

    private void ChangeColorTo(float r, float g, float b)
    {
        Color bgColor = bgImage.color;
        bgColor.r = r;
        bgColor.g = g;
        bgColor.b = b;
        bgColor.a = 1;
        bgImage.color = bgColor;
    }

    public void TurnBackgroundRed()
    {
        FadeInOutCanvas.Instance.FadeOutWithCallback(() =>
        {
            ChangeColorTo(0.6f, 0.1f, 0.1f);
            FadeInOutCanvas.Instance.FadeIn();
        });
    }

    public void TurnBackgroundBlue()
    {
        FadeInOutCanvas.Instance.FadeOutWithCallback(() =>
        {
            ChangeColorTo(0.05f, 0.2f, 0.4f);
            FadeInOutCanvas.Instance.FadeIn();
        });
    }

}
