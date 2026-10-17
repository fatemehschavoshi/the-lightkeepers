using UnityEngine;
using StarterAssets;

public class PlayerRespawn : MonoBehaviour
{
    public Transform startPoint;

    CharacterController cc;
    ThirdPersonController tpc;
    StarterAssetsInputs inputs;

    Vector3 spawnPos;
    Quaternion spawnRot;

    void Awake()
    {
        cc = GetComponent<CharacterController>();
        tpc = GetComponent<ThirdPersonController>();
        inputs = GetComponent<StarterAssetsInputs>();

        if (startPoint != null)
        {
            spawnPos = startPoint.position;
            spawnRot = startPoint.rotation;
        }
        else
        {
            spawnPos = transform.position;
            spawnRot = transform.rotation;
        }
    }

    public void Respawn()
    {
        if (cc != null) cc.enabled = false;

        transform.SetParent(null);
        transform.position = spawnPos;
        transform.rotation = spawnRot;

        if (cc != null) cc.enabled = true;

        if (tpc != null) tpc.enabled = true;
        if (inputs != null) inputs.enabled = true;

        BoatSimpleBoard.playerOnBoat = false;

        Debug.Log("Respawn DONE at " + spawnPos);
    }
}
