using UnityEngine;
using UnityEngine.UI;

public class Launcher : MonoBehaviour
{
    [SerializeField] Slider LaunchBAR;
    [SerializeField] GameObject Player;          // regular prefab instance (Rigidbody + Animator)
    [SerializeField] Animator PlayerAnimator;
    [SerializeField] GameObject Cannon;
    [SerializeField] GameManager gameManager;

    [Header("Animation")]
    [SerializeField] string IdleState = "Idle";
    [SerializeField] string LaunchTrigger = "Launch";
    [SerializeField] string BounceTrigger = "Bounce";

    [Header("Force")]
    [SerializeField] float ForceSpeed = 200f;
    [SerializeField] float MaxLaunchForce = 300f;
    [SerializeField] float BounceForce = 20f;

    [Header("Angle")]
    [SerializeField] float MaxAngle = 45f;
    [SerializeField] float AngleSpeed = 60f;

    Rigidbody playerRb;
    Vector3 startPos;
    Quaternion startRot;
    float launchForce;
    float launchAngle;

    bool forceMoving = true;
    bool angleMoving = true;
    bool launched;

    void Start()
    {
        if (LaunchBAR == null || Player == null || Cannon == null)
        {
            Debug.LogError("Assign the launch bar, player, and cannon.", this);
            enabled = false;
            return;
        }

        playerRb = Player.GetComponent<Rigidbody>();
        if (playerRb == null)
        {
            Debug.LogError("Player prefab needs a Rigidbody.", this);
            enabled = false;
            return;
        }

        if (PlayerAnimator == null)
            PlayerAnimator = Player.GetComponentInChildren<Animator>();

        startPos = Player.transform.position;
        startRot = Player.transform.rotation;
        playerRb.isKinematic = true;

        LaunchBAR.minValue = 0f;
        LaunchBAR.maxValue = MaxLaunchForce;
        LaunchBAR.value = 0f;
    }

    void Update()
    {
        if (launched) return;

        if (angleMoving)
        {
            launchAngle = Mathf.PingPong(Time.time * AngleSpeed, MaxAngle);
            Cannon.transform.localRotation = Quaternion.Euler(-launchAngle, 0f, 0f);
        }

        if (forceMoving)
        {
            launchForce = Mathf.PingPong(Time.time * ForceSpeed, MaxLaunchForce);
            LaunchBAR.value = launchForce;
        }
    }

    public void OnAngle()
    {
        angleMoving = false;
    }

    public void OnLaunch()
    {
        if (!enabled || launched) return;

        forceMoving = false;
        angleMoving = false;
        launched = true;

        playerRb.isKinematic = false;
        playerRb.linearVelocity = Cannon.transform.forward * launchForce;

        if (gameManager != null)
            gameManager.StartMovementCheck();
        else
            Debug.LogError("Assign the GameManager in the Launcher Inspector.", this);
    }

    public void OnBounce()
    {
        if (!enabled || !launched) return;

        Vector3 velocity = playerRb.linearVelocity;
        velocity.y = 0f;
        playerRb.linearVelocity = velocity;
        playerRb.AddForce(Vector3.up * BounceForce, ForceMode.VelocityChange);

    }

    public void ResetLauncher()
    {
        launched = false;
        forceMoving = true;
        angleMoving = true;
        launchForce = 0f;
        launchAngle = 0f;

        LaunchBAR.value = 0f;
        Cannon.transform.localRotation = Quaternion.identity;

        playerRb.linearVelocity = Vector3.zero;
        playerRb.angularVelocity = Vector3.zero;
        playerRb.isKinematic = true;
        Player.transform.SetPositionAndRotation(startPos, startRot);

        if (PlayerAnimator != null)
        {
            PlayerAnimator.ResetTrigger(LaunchTrigger);
            PlayerAnimator.ResetTrigger(BounceTrigger);
            PlayerAnimator.Play(IdleState, 0, 0f);
        }
    }
}