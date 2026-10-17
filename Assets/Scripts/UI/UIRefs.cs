using UnityEngine;

public class UIRefs : MonoBehaviour
{
    public static UIRefs I;

    [Header("HUD Reference")]
    public HUDController hud;

    void Awake()
    {
        if (I != null && I != this)
        {
            Destroy(gameObject);
            return;
        }

        I = this;
    }
}