using UnityEngine;
using UnityEngine.UI;

public class SymbolManager : MonoBehaviour
{
    public SymbolSlot[] symbolSlots;
    public GameObject victoryCanvas;
    public GameObject victoryImage;
    public GameObject victoryBookpage;
    [SerializeField] SymbolFeedback feedback;

    public void OnSymbolPlaced(SymbolSlot slot)
    {
        feedback.PlayPlacement(slot);
        CheckWin();
    }

    public void CheckWin()
    {
        if (!isActiveAndEnabled) return;

        foreach (var slot in symbolSlots)
        {
            if (!slot.IsCorrectPlacement()) return;
        }

        victoryCanvas.SetActive(true);
        victoryBookpage.SetActive(true);
        feedback.RevealCard(victoryImage.GetComponent<Image>());
        gameObject.SetActive(false);
    }
}
