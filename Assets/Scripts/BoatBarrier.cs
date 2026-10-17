using UnityEngine;

public class BoatBarrier : MonoBehaviour
{
    BoxCollider col;

    bool _lastCanUseBoat;
    bool _initialized;

    void Awake()
    {
        col = GetComponent<BoxCollider>();
        if (col == null)
            Debug.LogError("BoatBarrier: BoxCollider not found!");
    }

    void Update()
    {
        if (GlobalLightManager.Instance == null || col == null)
            return;

        bool canUseBoat = GlobalLightManager.Instance.CanUseBoat;

        if (!_initialized || canUseBoat != _lastCanUseBoat)
        {
            col.enabled = !canUseBoat;
            _lastCanUseBoat = canUseBoat;
            _initialized = true;
        }
    }
}
