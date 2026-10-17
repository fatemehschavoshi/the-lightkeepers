using UnityEngine;
using System.Collections;

public class CrackedPlatform : MonoBehaviour
{
    public float shakeDuration = 0.6f;
    public float shakeStrength = 0.02f;

    public AudioSource crackAudio;
    public Renderer targetRenderer;
    public Material crackedMaterial;

    Vector3 startLocalPosition;
    bool isShaking;

    Collider triggerCollider;
    Collider solidCollider;
    Rigidbody rb;

    void Awake()
    {
        startLocalPosition = transform.localPosition;

        if (targetRenderer == null)
            targetRenderer = GetComponentInChildren<Renderer>();

        rb = GetComponent<Rigidbody>();
        if (rb == null) rb = gameObject.AddComponent<Rigidbody>();
        rb.isKinematic = true;
        rb.useGravity = false;

        var cols = GetComponents<Collider>();
        foreach (var c in cols)
        {
            if (c.isTrigger && triggerCollider == null) triggerCollider = c;
            if (!c.isTrigger && solidCollider == null) solidCollider = c;
        }

        if (triggerCollider == null)
        {
            var bc = gameObject.AddComponent<BoxCollider>();
            bc.isTrigger = true;

            if (solidCollider != null)
            {
                Bounds b = solidCollider.bounds;
                bc.center = transform.InverseTransformPoint(b.center);

                Vector3 localSize = transform.InverseTransformVector(b.size);
                bc.size = new Vector3(Mathf.Abs(localSize.x), Mathf.Abs(localSize.y), Mathf.Abs(localSize.z));
            }
            else
            {
                bc.center = Vector3.zero;
                bc.size = Vector3.one;
            }

            triggerCollider = bc;
        }
    }

    void OnEnable()
    {
        startLocalPosition = transform.localPosition;
    }

    void OnTriggerEnter(Collider other)
    {
        if (isShaking) return;
        if (!other.CompareTag("Player")) return;

        StartCoroutine(ShakeRoutine());
    }

    IEnumerator ShakeRoutine()
    {
        isShaking = true;

        if (crackAudio != null)
            crackAudio.Play();

        if (targetRenderer != null && crackedMaterial != null)
            targetRenderer.material = crackedMaterial;

        float t = 0f;
        while (t < shakeDuration)
        {
            Vector3 offset = Random.insideUnitSphere * shakeStrength;
            transform.localPosition = startLocalPosition + offset;

            t += Time.deltaTime;
            yield return null;
        }

        transform.localPosition = startLocalPosition;
        isShaking = false;
    }
}
