using UnityEngine;

public class GhostOrbit : MonoBehaviour
{
    [SerializeField] Transform orbitTarget;
    [SerializeField] float radius = 2.6f;
    [SerializeField] float heightOffset = 0.0f;
    [SerializeField] float angularSpeedDeg = 55f;
    [SerializeField] bool clockwise = true;

    float angle;

    void Start()
    {
        angle = Random.Range(0f, 360f);
    }

    void Update()
    {
        if (orbitTarget == null) return;

        float dir = clockwise ? -1f : 1f;
        angle += dir * angularSpeedDeg * Time.deltaTime;

        float rad = angle * Mathf.Deg2Rad;

        Vector3 center = orbitTarget.position + Vector3.up * heightOffset;
        Vector3 offset = new Vector3(Mathf.Cos(rad), 0f, Mathf.Sin(rad)) * radius;

        transform.position = center + offset;

        Vector3 tangent = new Vector3(-Mathf.Sin(rad), 0f, Mathf.Cos(rad)) * dir;
        if (tangent.sqrMagnitude > 0.0001f)
            transform.rotation = Quaternion.LookRotation(tangent.normalized, Vector3.up);
    }

    public void SetTarget(Transform t) => orbitTarget = t;
}
