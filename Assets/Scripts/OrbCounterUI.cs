using UnityEngine;
using TMPro;

public class OrbCounterUI : MonoBehaviour
{
    public TMP_Text counterText;

    void Awake()
    {
        if (counterText == null)
            counterText = GetComponent<TMP_Text>();
    }

    public void UpdateCounter(int collected, int total)
    {
        if (counterText == null) return;

        counterText.text = $"Light Orbs: {collected}/{total}";
    }
}
