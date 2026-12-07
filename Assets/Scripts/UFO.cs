using UnityEngine;

public class UFO : MonoBehaviour
{
    [SerializeField] Transform ufo;
    [SerializeField] string PlayerTag = "Player";

    [Header("Lift")]
    [SerializeField] float LiftHeight = 50f;
    [SerializeField] float LiftSpeed = 10f;
    [SerializeField] float SpinSpeed = 90f;

    [Header("After release")]
    [SerializeField] float DepartureSpeed = 10f;
    [SerializeField] float DisappearDelay = 3f;

    [Header("Sound")]
    [SerializeField] AudioSource ufoAudioSource;
    [SerializeField] AudioClip ufoClip;

    Collider beam;
    Rigidbody player;
    Vector3 savedVelocity;
    Vector3 savedAngularVelocity;
    Quaternion startRotation;
    Vector3 startPivot;

    float lifted;
    float spinAngle;
    float departureTime;
    bool captured;
    bool released;

    void Awake()
    {
        beam = GetComponent<Collider>();

        if (ufo == null || beam == null || !beam.isTrigger ||
            LiftHeight <= 0f || LiftSpeed <= 0f ||
            DepartureSpeed < 0f || DisappearDelay < 0f)
        {
            Debug.LogError(
                "Assign the UFO, use a trigger collider, and check movement settings.",
                this
            );
            enabled = false;
        }
    }

    void OnTriggerEnter(Collider other)
    {
        if (!enabled || captured || released) return;

        Rigidbody body = other.attachedRigidbody;
        if (body == null || !body.CompareTag(PlayerTag) || body.isKinematic)
            return;

        player = body;
        savedVelocity = player.linearVelocity;
        savedAngularVelocity = player.angularVelocity;
        startRotation = player.rotation;

        Vector3 beamCenter = beam.bounds.center;
        startPivot = new Vector3(beamCenter.x, player.position.y, beamCenter.z);

        player.isKinematic = true;
        captured = true;

        if (ufoAudioSource != null && ufoClip != null)
            ufoAudioSource.PlayOneShot(ufoClip);
    }

    void FixedUpdate()
    {
        if (captured)
        {
            if (player == null)
            {
                captured = false;
                return;
            }

            float distance = Mathf.Min(
                LiftSpeed * Time.fixedDeltaTime,
                LiftHeight - lifted
            );

            lifted += distance;
            spinAngle += SpinSpeed * Time.fixedDeltaTime;

            Quaternion spin = Quaternion.AngleAxis(spinAngle, Vector3.right);
            player.MovePosition(startPivot + Vector3.up * lifted);
            player.MoveRotation(spin * startRotation);
            ufo.position += Vector3.up * distance;

            if (lifted >= LiftHeight)
            {
                ReleasePlayer();
                released = true;
            }
        }
        else if (released)
        {
            if (ufo == null)
            {
                released = false;
                return;
            }

            ufo.position += Vector3.up * DepartureSpeed * Time.fixedDeltaTime;
            departureTime += Time.fixedDeltaTime;

            if (departureTime >= DisappearDelay)
            {
                released = false;
                Destroy(ufo.gameObject);
            }
        }
    }

    void ReleasePlayer()
    {
        if (!captured) return;

        if (player != null)
        {
            player.isKinematic = false;
            player.linearVelocity = savedVelocity;
            player.angularVelocity = savedAngularVelocity;
            player.WakeUp();
        }

        captured = false;
        player = null;
    }

    // Call before resetting the player if a round can reset during capture.
    public void CancelCapture()
    {
        ReleasePlayer();
        lifted = 0f;
        spinAngle = 0f;
    }

    void OnDisable()
    {
        ReleasePlayer();
    }
}