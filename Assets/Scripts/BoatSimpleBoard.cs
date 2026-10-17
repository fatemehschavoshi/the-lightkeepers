using System;
using UnityEngine;
using StarterAssets;

public class BoatSimpleBoard : MonoBehaviour
{
    public Transform boatSeat;
    public Collider boatDeckCollider;
    public BoatAutoMove boatMover;

    public static bool playerOnBoat = false;
    public static event Action OnPlayerBoarded;

    bool playerInside;
    Transform playerTransform;

    CharacterController playerController;
    ThirdPersonController thirdPerson;
    StarterAssetsInputs starterInputs;

    void Start()
    {
        if (boatDeckCollider != null)
            boatDeckCollider.enabled = false;

        if (boatMover == null)
            boatMover = GetComponentInParent<BoatAutoMove>();
    }

    void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player"))
            return;

        playerInside = true;
        playerTransform = other.transform;

        playerController = other.GetComponent<CharacterController>();
        thirdPerson = other.GetComponent<ThirdPersonController>();
        starterInputs = other.GetComponent<StarterAssetsInputs>();
    }

    void OnTriggerExit(Collider other)
    {
        if (!other.CompareTag("Player"))
            return;

        playerInside = false;
        playerTransform = null;
        playerController = null;
        thirdPerson = null;
        starterInputs = null;
    }

    void Update()
    {
        if (!playerInside || GlobalLightManager.Instance == null)
            return;

        if (playerOnBoat)
            return;

        if (GlobalLightManager.Instance.CanUseBoat && Input.GetKeyDown(KeyCode.E))
            BoardBoat();
    }

    void BoardBoat()
    {
        if (playerTransform == null || boatSeat == null)
            return;

        if (boatDeckCollider != null)
            boatDeckCollider.enabled = true;

        if (thirdPerson != null) thirdPerson.enabled = false;
        if (starterInputs != null) starterInputs.enabled = false;

        if (playerController != null) playerController.enabled = false;

        playerTransform.SetParent(null);

        Vector3 safePos = boatSeat.position + Vector3.up * 0.2f;
        playerTransform.position = safePos;
        playerTransform.rotation = boatSeat.rotation;

        playerTransform.SetParent(boatSeat, true);

        playerOnBoat = true;

        if (boatMover != null)
            boatMover.StartMove();

        OnPlayerBoarded?.Invoke();
    }
}
