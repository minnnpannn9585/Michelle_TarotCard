using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class SymbolFeedback : MonoBehaviour
{
    [SerializeField] Sprite rippleSprite;
    [SerializeField] AudioSource audioSource;
    [SerializeField] AudioClip placementSound;
    [SerializeField] AudioClip correctSound;

    public void PlayPlacement(SymbolSlot slot)
    {
        audioSource.PlayOneShot(placementSound);
        StartCoroutine(Ripple(slot));
    }

    IEnumerator Ripple(SymbolSlot slot)
    {
        var ring = new GameObject("Placement ripple").AddComponent<SpriteRenderer>();
        ring.transform.SetParent(slot.transform, false);
        ring.sprite = rippleSprite;
        var slotRenderer = slot.GetComponent<SpriteRenderer>();
        ring.sortingLayerID = slotRenderer.sortingLayerID;
        ring.sortingOrder = slot.currentCharacter.GetComponent<SpriteRenderer>().sortingOrder + 1;
        float diameter = slot.GetComponent<BoxCollider2D>().size.x / rippleSprite.bounds.size.x;

        for (float t = 0f; t < 1f; t += Time.unscaledDeltaTime / 0.48f)
        {
            float expansion = 1f - (1f - t) * (1f - t);
            ring.transform.localScale = Vector3.one * (diameter * Mathf.Lerp(0.8f, 2.15f, expansion));
            ring.color = new Color(1f, 1f, 1f, 1f - t);
            yield return null;
        }
        Destroy(ring.gameObject);
    }

    public void RevealCard(Image cardFace)
    {
        audioSource.PlayOneShot(correctSound);
        StartCoroutine(FadeIn(cardFace));
    }

    IEnumerator FadeIn(Image cardFace)
    {
        const float duration = 0.8f;
        Color visible = cardFace.color;
        Color transparent = visible;
        transparent.a = 0f;
        cardFace.color = transparent;
        cardFace.gameObject.SetActive(true);

        for (float elapsed = 0f; elapsed < duration; elapsed += Time.unscaledDeltaTime)
        {
            float alpha = Mathf.SmoothStep(0f, 1f, elapsed / duration);
            cardFace.color = Color.Lerp(transparent, visible, alpha);
            yield return null;
        }
        cardFace.color = visible;
    }
}
