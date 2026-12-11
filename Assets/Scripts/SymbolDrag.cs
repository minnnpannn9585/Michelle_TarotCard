using UnityEngine;

public class SymbolDrag : MonoBehaviour
{
    public SymbolManager symbolManager;
    public GameObject[] cardObjects;
    [Range(0.5f, 1f)] public float dragAlpha = 0.7f;
    public int characterId = -1;

    Vector3 homePosition;
    Vector3 restScale;
    Quaternion restRotation;
    SpriteRenderer spriteRenderer;
    Color restColor;
    Vector3 mouseOffset;
    bool dragging;
    bool hovered;
    float hoverAmount;
    float placementTime = -1f;
    SymbolSlot boundSlot;

    void Awake()
    {
        homePosition = transform.position;
        restScale = transform.localScale;
        restRotation = transform.localRotation;
        spriteRenderer = GetComponent<SpriteRenderer>();
        restColor = spriteRenderer.color;
    }

    void OnMouseEnter() => hovered = true;
    void OnMouseExit() => hovered = false;

    void Update()
    {
        bool highlight = hovered && !dragging;
        hoverAmount = Mathf.MoveTowards(hoverAmount, highlight ? 1f : 0f, Time.unscaledDeltaTime / 0.12f);
        float t = Mathf.Clamp01((Time.unscaledTime - placementTime) / 0.26f);
        float pulse = t < 1f ? Mathf.Sin(t * Mathf.PI) * (1f - t) : 0f;
        transform.localScale = restScale * (1f + hoverAmount * 0.07f + pulse * 0.22f);
        float angle = Mathf.Sin(Time.unscaledTime * 7f) * 3f * hoverAmount;
        transform.localRotation = restRotation * Quaternion.Euler(0f, 0f, angle);
    }

    Vector3 MouseWorldPosition()
    {
        Vector3 point = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        point.z = transform.position.z;
        return point;
    }

    void OnMouseDown()
    {
        UnbindSlot();
        mouseOffset = transform.position - MouseWorldPosition();
        dragging = true;
        placementTime = -1f;
        var color = restColor;
        color.a *= dragAlpha;
        spriteRenderer.color = color;
    }

    void OnMouseDrag()
    {
        if (dragging)
            transform.position = MouseWorldPosition() + mouseOffset;
    }

    void OnMouseUp()
    {
        if (!dragging) return;
        dragging = false;
        spriteRenderer.color = restColor;

        foreach (var card in cardObjects)
        {
            var collider = card.GetComponent<BoxCollider2D>();
            var slot = card.GetComponent<SymbolSlot>();
            if (collider == null || slot == null || slot.isFilled || !collider.OverlapPoint(transform.position))
                continue;

            transform.position = slot.transform.position;
            boundSlot = slot;
            slot.isFilled = true;
            slot.currentCharacter = gameObject;
            slot.currentCharacterId = characterId;
            placementTime = Time.unscaledTime;
            symbolManager.OnSymbolPlaced(slot);
            return;
        }

        ResetCharacterPosition();
    }

    public void ResetCharacterPosition()
    {
        UnbindSlot();
        dragging = false;
        hovered = false;
        hoverAmount = 0f;
        placementTime = -1f;
        transform.position = homePosition;
        transform.localScale = restScale;
        transform.localRotation = restRotation;
        spriteRenderer.color = restColor;
    }

    void UnbindSlot()
    {
        if (boundSlot == null) return;

        boundSlot.isFilled = false;
        boundSlot.currentCharacter = null;
        boundSlot.currentCharacterId = -1;
        boundSlot = null;
    }
}
