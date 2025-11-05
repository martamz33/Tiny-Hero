using System.Collections;
using UnityEngine;

public class MenuIntroFade : MonoBehaviour
{
    public CanvasGroup blackFadePanel;  // Fondo negro que cubre toda la pantalla
    public CanvasGroup logoGroup;
    public CanvasGroup textsGroup;
    public bool hasFinished = false;

    void Start()
    {
        // Inicializamos las opacidades
        blackFadePanel.alpha = 1f;
        logoGroup.alpha = 0f;
        textsGroup.alpha = 0f;

        StartCoroutine(IntroSequence());
    }

    IEnumerator IntroSequence()
    {
        // Fade out del fondo negro
        yield return StartCoroutine(FadeCanvasGroup(blackFadePanel, 1f, 0f, 2f));
        
        // Fade in del logo
        yield return StartCoroutine(FadeCanvasGroup(logoGroup, 0f, 1f, 2f));
        
        // Esperamos un momento opcional
        yield return new WaitForSeconds(0.5f);
        
        // Fade in de los textos
        yield return StartCoroutine(FadeCanvasGroup(textsGroup, 0f, 1f, 1.5f));

        hasFinished = true;
    }

    IEnumerator FadeCanvasGroup(CanvasGroup cg, float from, float to, float duration)
    {
        float elapsed = 0f;
        cg.alpha = from;
        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            cg.alpha = Mathf.Lerp(from, to, elapsed / duration);
            yield return null;
        }
        cg.alpha = to;
    }
}
