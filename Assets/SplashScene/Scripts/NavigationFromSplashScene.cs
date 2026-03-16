using UnityEngine;
using UnityEngine.SceneManagement;

public class NavigationFromSplashScene : MonoBehaviour
{
        [SerializeField] private FadeInOutSplashScene fadeInOutCanvas;

        private void LoadScene(string sceneName)
        {
                if (!fadeInOutCanvas)
                {
                        Debug.LogError("No fadeInOutCanvas set in NavigationFromSplashScene");
                        return;
                }
                fadeInOutCanvas.FadeOutWithCallback(() =>
                {
                        fadeInOutCanvas.enabled = false;
                        SceneManager.LoadScene(sceneName);
                });
        }

        public void LoadFadeInOutScene()
        {
                LoadScene("FadeInOut");
        }
}
