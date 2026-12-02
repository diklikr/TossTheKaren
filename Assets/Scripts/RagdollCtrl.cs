using System.Collections.Generic;
using UnityEngine;

public class RagdollCtrl : MonoBehaviour
{
    [SerializeField] Rigidbody flightBody;
    [SerializeField] Collider flightCollider;
    [SerializeField] Animator playerAnimator;

    [Header("Ragdoll activation")]
    [SerializeField, Min(0f)] float maxRagdollSpeed = 5f;
    [SerializeField, Min(0f)] float slowTime = 0.3f;

    Rigidbody[] limbBodies;
    Collider[] limbColliders;
    float slowFor;
    bool flying;
    bool initialized;

    void Awake()
    {
        if (flightBody == null || flightCollider == null || playerAnimator == null ||
            flightBody.transform != transform ||
            flightCollider.attachedRigidbody != flightBody)
        {
            Debug.LogError(
                "Assign the root Rigidbody, its flight collider, and Karen's Animator.",
                this
            );
            enabled = false;
            return;
        }

        Rigidbody[] allBodies = GetComponentsInChildren<Rigidbody>(true);
        List<Rigidbody> limbs = new List<Rigidbody>();
        List<Collider> colliders = new List<Collider>();

        foreach (Rigidbody body in allBodies)
        {
            if (body == flightBody) continue;

            limbs.Add(body);

            foreach (Collider limbCollider in body.GetComponentsInChildren<Collider>(true))
            {
                if (limbCollider.attachedRigidbody == body)
                    colliders.Add(limbCollider);
            }
        }

        if (limbs.Count == 0 || colliders.Count == 0)
        {
            Debug.LogError("Karen needs limb rigidbodies and colliders.", this);
            enabled = false;
            return;
        }

        limbBodies = limbs.ToArray();
        limbColliders = colliders.ToArray();
        initialized = true;
    }

    public bool Launch(Vector3 velocity)
    {
        if (!initialized || !enabled || flying) return false;

        foreach (Rigidbody body in limbBodies)
            body.isKinematic = true;

        foreach (Collider limbCollider in limbColliders)
            limbCollider.enabled = false;

        flightCollider.enabled = true;
        flightBody.isKinematic = false;
        flightBody.linearVelocity = velocity;
        flightBody.angularVelocity = Vector3.zero;

        slowFor = 0f;
        flying = true;
        return true;
    }

    void FixedUpdate()
    {
        if (!flying) return;

        if (flightBody.linearVelocity.magnitude <= maxRagdollSpeed)
        {
            slowFor += Time.fixedDeltaTime;
            if (slowFor >= slowTime)
                EnableRagdoll();
        }
        else
        {
            slowFor = 0f;
        }
    }

    void EnableRagdoll()
    {
        Vector3 velocity = flightBody.linearVelocity;
        Vector3 angularVelocity = flightBody.angularVelocity;
        Vector3 center = flightBody.worldCenterOfMass;

        playerAnimator.enabled = false;
        flightCollider.enabled = false;
        flightBody.isKinematic = true;

        foreach (Rigidbody body in limbBodies)
        {
            body.isKinematic = false;
            body.linearVelocity =
                velocity + Vector3.Cross(angularVelocity, body.worldCenterOfMass - center);
            body.angularVelocity = angularVelocity;
        }

        foreach (Collider limbCollider in limbColliders)
            limbCollider.enabled = true;

        flying = false;
    }

    public void ResetController()
    {
        if (!initialized) return;

        flying = false;
        slowFor = 0f;

        if (!flightBody.isKinematic)
        {
            flightBody.linearVelocity = Vector3.zero;
            flightBody.angularVelocity = Vector3.zero;
        }

        flightBody.isKinematic = true;
        flightCollider.enabled = false;

        foreach (Rigidbody body in limbBodies)
            body.isKinematic = true;

        foreach (Collider limbCollider in limbColliders)
            limbCollider.enabled = false;
    }
}