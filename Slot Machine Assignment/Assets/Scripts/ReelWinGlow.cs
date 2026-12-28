using System.Collections;
using UnityEngine;
using UnityEngine.UI;

// Creates the pulsing light around the reels when the player wins
public class ReelWinGlow : MonoBehaviour
{
    [SerializeField] private Image[] glowImages;
    [SerializeField] private float pulseSpeed = 6f;
    [SerializeField] private float maxAlpha = 0.85f;
    [SerializeField] private float maxScale = 1.2f;

    private Coroutine glowRoutine;

    // Stops any old glow first and then starts a fresh one in the chosen colour
    public void PlayGlow(Color tint)
    {
        StopGlow();
        glowRoutine = StartCoroutine(GlowPulse(tint));
    }

    // Ends the pulsing then hides the lights and puts them back to normal size
    public void StopGlow()
    {
        if (glowRoutine != null)
        {
            StopCoroutine(glowRoutine);
            glowRoutine = null;
        }

        foreach (var img in glowImages)
        {
            if (img == null) continue;
            img.gameObject.SetActive(false);
            img.rectTransform.localScale = Vector3.one;
        }
    }

    // Turns the lights on and keeps them breathing until someone calls stop
    private IEnumerator GlowPulse(Color tint)
    {
        foreach (var img in glowImages)
        {
            if (img != null) img.gameObject.SetActive(true);
        }

        float t = 0f;
        // A smooth wave moves up and down so the glow grows bright and big then soft and small
        while (true)
        {
            t += Time.deltaTime * pulseSpeed;
            float wave = (Mathf.Sin(t) + 1f) * 0.5f;

            Color c = tint;
            c.a = Mathf.Lerp(0.25f, maxAlpha, wave);
            float s = Mathf.Lerp(0.95f, maxScale, wave);

            foreach (var img in glowImages)
            {
                if (img == null) continue;
                img.color = c;
                img.rectTransform.localScale = new Vector3(s, s, 1f);
            }

            yield return null;
        }
    }
}