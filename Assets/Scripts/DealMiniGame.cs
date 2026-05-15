using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using TMPro;

public class DealMiniGame : MonoBehaviour
{
    public enum State { Idle, Dealing, Running, Result }
    [Header("References")]
    public RectTransform trackArea;
    public RectTransform marker;
    public RectTransform successZone;
    public TextMeshProUGUI statusText;
    public GameObject trackAreaObject;

    [Header("Gameplay Settings")]
    public float speed = 200f;
    public Vector2 successZoneSize = new Vector2(1.50f, 1.50f);
    public bool randomizeZone = true;
    public Vector2 zoneSizeRange = new Vector2(0.18f, 0.32f);
    public Vector2 zoneCenterClamp = new Vector2(0.15f, 0.85f);
    public bool autoStartOnEnable = false;

    [Header("Input")]
    public KeyCode actionKey = KeyCode.Space;
    public float maxDealDuration = 3f;

    [Header("Owner")]
    [HideInInspector] public Customer owner;

    private void Awake()
    {
        owner = GetComponent<Customer>();
    }

    private State currentState = State.Idle;
    private float t; // normalized position 0-1 (left to right)
    private int direction = 1; // 1 for right, -1 for left
    private bool isSuccess;
    private float startTime;

    private void Start()
    {
        statusText.text = $"Get RM{owner.moneyAmount} or get CHASED!";
    }

    private void OnEnable()
    {
        if (autoStartOnEnable)
            StartMiniGame();
    }

    private void Update()
    {
        if (currentState != State.Running)
            return;

        // Move the marker back and forth
        t += direction * speed * Time.deltaTime / 100f;

        // Bounce at edges
        if (t >= 1f)
        {
            t = 1f;
            direction = -1;
        }
        else if (t <= 0f)
        {
            t = 0f;
            direction = 1;
        }

        // Update marker position
        UpdateMarkerPosition();

        // Auto-fail if the player takes too long
        if (Time.time - startTime >= maxDealDuration)
        {
            StopMarker(true);
            return;
        }

        // Check for input
        if (Input.GetKeyDown(actionKey))
        {
            StopMarker();
        }
    }

    public void StartMiniGame()
    {
        // Cancel any pending invocations from previous mini-games
        CancelInvoke("ReturnToIdle");

        if (trackAreaObject != null) trackAreaObject.SetActive(true);

        currentState = State.Dealing;
        t = 0f;
        direction = 1;
        startTime = Time.time;

        // Randomize success zone
        RandomizeSuccessZone();

        // Start running
        currentState = State.Running;
    }

    private void UpdateMarkerPosition()
    {
        if (marker == null || trackArea == null)
            return;

        // Calculate marker position based on track area width
        float trackWidth = trackArea.rect.width;
        float newX = Mathf.Lerp(-trackWidth / 2f, trackWidth / 2f, t);
        marker.anchoredPosition = new Vector2(newX, marker.anchoredPosition.y);
    }

    private void RandomizeSuccessZone()
    {
        if (!randomizeZone || successZone == null || trackArea == null)
            return;

        // Randomize zone size
        float randomSize = Random.Range(zoneSizeRange.x, zoneSizeRange.y);
        successZone.sizeDelta = new Vector2(trackArea.rect.width * randomSize, successZone.sizeDelta.y);

        // Randomize zone position
        float trackWidth = trackArea.rect.width;
        float zoneWidth = successZone.sizeDelta.x;
        float minPos = -trackWidth / 2f + zoneWidth / 2f;
        float maxPos = trackWidth / 2f - zoneWidth / 2f;

        float randomCenterPos = Random.Range(minPos, maxPos);
        successZone.anchoredPosition = new Vector2(randomCenterPos, successZone.anchoredPosition.y);
    }

    private void StopMarker(bool timedOut = false)
    {
        if (currentState != State.Running)
            return;

        // Prevent stopping too early to avoid accidental failures
        if (!timedOut && Time.time - startTime < 0.5f)
            return;

        currentState = State.Result;

        // Check if marker is within success zone
        isSuccess = !timedOut && IsMarkerInZone();

        // Invoke appropriate event on owner
        if (isSuccess && owner != null)
        {
            owner.OnDealSuccess();
        }
        else if (!isSuccess && owner != null)
        {
            owner.OnDealFailure();
        }

        // Hide UI and return to idle after result
        if (trackAreaObject != null)
            trackAreaObject.SetActive(false);
        Invoke("ReturnToIdle", 0.5f);
    }

    private bool IsMarkerInZone()
    {
        if (marker == null || successZone == null)
            return false;

        float markerX = marker.anchoredPosition.x;
        float zoneLeft = successZone.anchoredPosition.x - successZone.sizeDelta.x / 2f;
        float zoneRight = successZone.anchoredPosition.x + successZone.sizeDelta.x / 2f;

        return markerX >= zoneLeft && markerX <= zoneRight;
    }

    private void ReturnToIdle()
    {
        currentState = State.Idle;
    }

    public State GetCurrentState()
    {
        return currentState;
    }

    public bool IsSuccess()
    {
        return isSuccess;
    }
}

