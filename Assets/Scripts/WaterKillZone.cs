using UnityEngine;

public class WaterKillZone : MonoBehaviour
{
    public float respawnDelay = 0.5f;

    PlayerRespawn _pendingRespawn;

    void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player"))
            return;

        if (BoatSimpleBoard.playerOnBoat)
        {
            Debug.Log("Player is on boat, ignore water.");
            return;
        }

        if (SceneAudio.I != null)
            SceneAudio.I.SFX_PlayerHurt();

        Debug.Log("Water trigger with: " + other.name);

        PlayerRespawn resp = other.GetComponentInParent<PlayerRespawn>();
        if (resp == null)
        {
            Debug.LogError("WaterKillZone: PlayerRespawn not found on player!");
            return;
        }

        _pendingRespawn = resp;
        Invoke(nameof(CallRespawn), respawnDelay);
    }

    void CallRespawn()
    {
        if (_pendingRespawn != null)
        {
            _pendingRespawn.Respawn();
            _pendingRespawn = null;
        }
    }
}
