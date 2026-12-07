using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class PlayerHUD : MonoBehaviour
{
    [SerializeField] Launcher launcher;

    [SerializeField] Button launchButton;
    [SerializeField] Button angleButton;
    [SerializeField] Button shootKaren;

    [Header("Button sounds")]
    [SerializeField] AudioSource audioSource;
    [SerializeField] AudioClip launchSound;
    [SerializeField] AudioClip angleSound;
    [SerializeField] AudioClip bounceSound;

    [Header("Explosion")]
    [SerializeField] GameObject explosionPrefab;
    [SerializeField] Transform explosionTransform;

    [Header("Force slider (shown with the launch button)")]
    [SerializeField] Slider launchSlider;
    [SerializeField] RawImage explod;

    [Header("Player height slider")]
    [SerializeField] Slider PlayerHeightSlider;
    [SerializeField] Transform Player;
    [SerializeField] float MaxHeight = 1000f;

    [Header("Distance tracker")]
    [SerializeField] TMP_Text distanceText;
    Vector3 startPosition;
    Quaternion startRotation;

    [Header("Bounce counter")]
    [SerializeField] List<RawImage> bounceImages = new List<RawImage>();

    [Header("Round results")]
    [SerializeField] TMP_Text distanceResult1;
    [SerializeField] TMP_Text distanceResult2;
    [SerializeField] TMP_Text heightResult1;
    [SerializeField] TMP_Text heightResult2;

    float maxHeightReached;
    int lastShownHeight = -1;

    int bouncesLeft;
    float startX;
    float maxDistance;
    int lastShownDistance = -1;

    bool trackingScore;
    int reportedScore;

    void Start()
    {
        startPosition = Player.position;
        startRotation = Player.rotation;
        ResetHUD();

        if (audioSource == null)
            Debug.LogWarning("Assign an AudioSource for button sounds.", this);

        if (launchSound == null || angleSound == null || bounceSound == null)
            Debug.LogWarning("Assign all three button sound clips.", this);

        if (explosionPrefab == null || explosionTransform == null)
            Debug.LogWarning("Assign the explosion prefab and transform.", this);
    }

    void Update()
    {
        UpdateHeightSlider();
        UpdateDistance();
    }

    public void ResetHUD()
    {
        trackingScore = false;
        reportedScore = 0;

        angleButton.gameObject.SetActive(true);
        launchButton.gameObject.SetActive(false);
        launchSlider.gameObject.SetActive(false);
        explod.gameObject.SetActive(false);
        shootKaren.gameObject.SetActive(false);

        PlayerHeightSlider.minValue = 0f;
        PlayerHeightSlider.maxValue = MaxHeight;
        PlayerHeightSlider.value = 0f;
        Player.SetPositionAndRotation(startPosition, startRotation);

        startX = Player.position.x;
        maxDistance = 0f;
        lastShownDistance = -1;

        if (distanceText != null)
            distanceText.text = "0m";

        bouncesLeft = bounceImages.Count;
        foreach (RawImage img in bounceImages)
            img.gameObject.SetActive(true);

        maxHeightReached = 0f;
        lastShownHeight = 0;

        if (distanceResult1 != null) distanceResult1.text = "0m";
        if (distanceResult2 != null) distanceResult2.text = "0m";
        if (heightResult1 != null) heightResult1.text = "0m";
        if (heightResult2 != null) heightResult2.text = "0m";
    }

    public void StartScoreTracking()
    {
        reportedScore = 0;
        trackingScore = true;
        UpdateDistance();
    }

    public int FinishScoreTracking()
    {
        UpdateDistance();
        trackingScore = false;
        return reportedScore;
    }

    void UpdateHeightSlider()
    {
        if (Player == null) return;

        if (PlayerHeightSlider != null)
            PlayerHeightSlider.value = Mathf.Clamp(Player.position.y, 0f, MaxHeight);

        if (!trackingScore) return;

        maxHeightReached = Mathf.Max(maxHeightReached, Player.position.y);
        int current = Mathf.FloorToInt(maxHeightReached);

        if (current != lastShownHeight)
        {
            lastShownHeight = current;
            if (heightResult1 != null) heightResult1.text = current + "m";
            if (heightResult2 != null) heightResult2.text = current + "m";
        }
    }

    void UpdateDistance()
    {
        if (Player == null) return;

        maxDistance = Mathf.Max(maxDistance, Player.position.x - startX);
        int current = Mathf.FloorToInt(maxDistance);

        if (current != lastShownDistance)
        {
            lastShownDistance = current;
            if (distanceText != null) distanceText.text = current + "m";
            if (distanceResult1 != null) distanceResult1.text = current + "m";
            if (distanceResult2 != null) distanceResult2.text = current + "m";
        }

        if (trackingScore && current > reportedScore)
        {
            int addedPoints = current - reportedScore;
            reportedScore = current;
            Monou.GameScraper.Advance(addedPoints);
        }
    }

    void PlaySound(AudioClip clip)
    {
        if (audioSource != null && clip != null)
            audioSource.PlayOneShot(clip);
    }

    void SpawnExplosion()
    {
        if (explosionPrefab != null && explosionTransform != null)
        {
            Instantiate(
                explosionPrefab,
                explosionTransform.position,
                explosionTransform.rotation
            );
        }
    }

    public void SetAngle()
    {
        PlaySound(angleSound);
        angleButton.gameObject.SetActive(false);
        launcher.OnAngle();
        launchButton.gameObject.SetActive(true);
        launchSlider.gameObject.SetActive(true);
        explod.gameObject.SetActive(true);
    }

    public void LaunchButton()
    {
        PlaySound(launchSound);
        SpawnExplosion();
        launchButton.gameObject.SetActive(false);
        launchSlider.gameObject.SetActive(false);
        explod.gameObject.SetActive(false);
        launcher.OnLaunch();
        shootKaren.gameObject.SetActive(bouncesLeft > 0);
    }

    public void InAirBounce()
    {
        if (bouncesLeft <= 0) return;

        PlaySound(bounceSound);
        SpawnExplosion();
        launcher.OnBounce();

        bounceImages[bounceImages.Count - bouncesLeft].gameObject.SetActive(false);
        bouncesLeft--;

        if (bouncesLeft <= 0)
            shootKaren.gameObject.SetActive(false);
    }
}