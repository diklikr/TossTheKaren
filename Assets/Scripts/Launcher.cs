using UnityEngine;
using UnityEngine.UI;

public class Launcher : MonoBehaviour
{
    [SerializeField] Slider LaunchBAR;
    [SerializeField] Transform RagdollRoot;
    [SerializeField] Animator PlayerAnimator;
    [SerializeField] GameObject Cannon;
    [SerializeField] RagdollCtrl ragdollCtrl;

    [Header("Force")]
    [SerializeField] float ForceSpeed = 200f;
    [SerializeField] float MaxLaunchForce = 300f;
    [SerializeField] float BounceForce = 20f;

    [Header("Angle")]
    [SerializeField] float MaxAngle = 45f;
    [SerializeField] float AngleSpeed = 60f;

    [SerializeField] GameManager gameManager;

    Rigidbody[] ragdollBodies;
    float launchForce;
    float launchAngle;

    bool forceMoving = true;
    bool angleMoving = true;
    bool launched;
    bool animatorWasEnabled;

    void Start()
    {
        if (LaunchBAR == null || RagdollRoot == null || Cannon == null ||
            ragdollCtrl == null)
        {
            Debug.LogError("Assign the launch bar, ragdoll root, cannon, and RagdollCtrl.", this);
            enabled = false;
            return;
        }

        ragdollBodies = RagdollRoot.GetComponentsInChildren<Rigidbody>();

        if (ragdollBodies.Length == 0)
        {
            Debug.LogError("No rigidbodies found on Karen.", this);
            enabled = false;
            return;
        }

        animatorWasEnabled = PlayerAnimator != null && PlayerAnimator.enabled;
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

        Vector3 launchVelocity = Cannon.transform.forward * launchForce;
        if (!ragdollCtrl.Launch(launchVelocity)) return;

        forceMoving = false;
        angleMoving = false;
        launched = true;

        if (gameManager != null)
            gameManager.StartMovementCheck();
        else
            Debug.LogError("Assign the GameManager in the Launcher Inspector.", this);
    }

    public void OnBounce()
    {
        if (!enabled || !launched) return;

        foreach (Rigidbody rb in ragdollBodies)
        {
            if (rb.isKinematic) continue;

            Vector3 velocity = rb.linearVelocity;
            velocity.y = 0f;
            rb.linearVelocity = velocity;
            rb.AddForce(Vector3.up * BounceForce, ForceMode.VelocityChange);
        }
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

        ragdollCtrl.ResetController();

        if (PlayerAnimator != null)
            PlayerAnimator.enabled = animatorWasEnabled;
    }
}