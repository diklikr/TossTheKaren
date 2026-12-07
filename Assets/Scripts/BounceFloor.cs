using UnityEngine;

public class BounceFloor : MonoBehaviour
{
    [SerializeField] string PlayerTag = "Player";

    [Header("Bounce")]
    [SerializeField] float BounceForce = 25f;
    [SerializeField, Range(0f, 90f)] float BounceAngle = 60f;
    [SerializeField] bool ForwardIsRight = true;

    [Header("Squash effect")]
    [SerializeField] float SquashAmount = 0.5f;
    [SerializeField] float SquashTime = 0.15f;

    [Header("Sound")]
    [SerializeField] AudioSource bounceAudioSource;
    [SerializeField] AudioClip bounceClip;

    Vector3 startScale;
    float squashTimer;

    void Start()
    {
        startScale = transform.localScale;
    }

    void Update()
    {
        if (squashTimer > 0f && SquashTime > 0f)
        {
            squashTimer -= Time.deltaTime;
            float t = 1f - Mathf.Clamp01(squashTimer / SquashTime);
            float y = Mathf.Lerp(startScale.y * SquashAmount, startScale.y, t);
            transform.localScale = new Vector3(startScale.x, y, startScale.z);
        }
        else
        {
            transform.localScale = startScale;
        }
    }

    void OnCollisionEnter(Collision collision)
    {
        Rigidbody player = collision.rigidbody;
        if (player == null || !player.CompareTag(PlayerTag) || player.isKinematic)
            return;

        float rad = BounceAngle * Mathf.Deg2Rad;
        float side = ForwardIsRight ? 1f : -1f;
        Vector3 direction = new Vector3(
            Mathf.Cos(rad) * side,
            Mathf.Sin(rad),
            0f
        );

        Vector3 velocity = player.linearVelocity;
        if (velocity.y < 0f) velocity.y = 0f;
        player.linearVelocity = velocity;
        player.AddForce(direction * BounceForce, ForceMode.VelocityChange);

        if (bounceAudioSource != null && bounceClip != null)
            bounceAudioSource.PlayOneShot(bounceClip);

        squashTimer = SquashTime;
    }
}