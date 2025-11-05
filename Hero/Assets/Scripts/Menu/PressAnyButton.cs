using UnityEngine;
using UnityEngine.SceneManagement;

public class PressAnyButton : MonoBehaviour
{
    public CanvasGroup fadeCanvasGroup;   // Panel negro con CanvasGroup
    public float fadeDuration = 1f;       // Tiempo de fade out
    public AudioSource audioSource;       // Audio que se reproduce al pulsar
    public AudioClip pressSound;          // Sonido del boton
    public MenuIntroFade introFade;       // Referencia al fade de intro
    public bool waitForSound = true;      // Esperar a que el sonido acabe
    private bool hasPressed = false;

    void Update()
    {
        if (!hasPressed && introFade != null && introFade.hasFinished && Input.anyKeyDown)
        {
            hasPressed = true;

            if (audioSource != null && pressSound != null)
            {
                audioSource.PlayOneShot(pressSound);
            }

            StartCoroutine(FadeOutAndLoadScene());
        }
    }

    private System.Collections.IEnumerator FadeOutAndLoadScene()
    {
        if (waitForSound && audioSource != null && pressSound != null)
        {
            yield return new WaitForSeconds(pressSound.length);
        }

        float elapsedTime = 0f;
        while (elapsedTime < fadeDuration)
        {
            elapsedTime += Time.deltaTime;
            float alpha = Mathf.Lerp(0f, 1f, elapsedTime / fadeDuration);
            if (fadeCanvasGroup != null)
                fadeCanvasGroup.alpha = alpha;

            yield return null;
        }

        if (fadeCanvasGroup != null)
            fadeCanvasGroup.alpha = 1f;

        SceneManager.LoadScene("Level1");
    }
}
