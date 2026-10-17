using UnityEngine;

public class BoatAutoMove : MonoBehaviour
{
    public float moveSpeed = 2f;
    public bool moveOnBoardOnly = true;
    public Vector3 localMoveDirection = Vector3.forward;
    public Rigidbody rb;

    bool _moving;

    void Awake()
    {
        if (rb == null) rb = GetComponent<Rigidbody>();
        if (rb != null)
        {
            rb.isKinematic = true;
            rb.useGravity = false;
        }
    }

    void Update()
    {
        if (rb == null)
        {
            if (moveOnBoardOnly) _moving = BoatSimpleBoard.playerOnBoat;
            if (_moving) MoveTransformStep();
        }
        else
        {
            if (moveOnBoardOnly) _moving = BoatSimpleBoard.playerOnBoat;
        }
    }

    void FixedUpdate()
    {
        if (rb == null) return;
        if (_moving) MoveRigidbodyStep();
    }

    public void StartMove() => _moving = true;
    public void StopMove() => _moving = false;

    void MoveRigidbodyStep()
    {
        Vector3 dirWorld = transform.TransformDirection(localMoveDirection.normalized);
        Vector3 next = rb.position + dirWorld * moveSpeed * Time.fixedDeltaTime;
        rb.MovePosition(next);
    }

    void MoveTransformStep()
    {
        Vector3 dirWorld = transform.TransformDirection(localMoveDirection.normalized);
        Vector3 next = transform.position + dirWorld * moveSpeed * Time.deltaTime;
        transform.position = next;
    }
}
