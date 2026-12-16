
using UnityEngine;
using UnityEngine.Events;

public class RaceManager : MonoBehaviour
{
    public int totalLaps = 3;
    public int currentLap = 1;

    public float countdownDuration = 3f;

    public bool raceStarted = false;
    public bool raceFinished = false;

    public UnityEvent onRaceStart;
    public UnityEvent onRaceFinish;

    private float countdownTimer;

    void Start()
    {
        countdownTimer = countdownDuration;
        raceStarted = false;
        raceFinished = false;
    }

    void Update()
    {
        if (!raceStarted && !raceFinished)
        {
            countdownTimer -= Time.deltaTime;

            if (countdownTimer <= 0f)
            {
                StartRace();
            }
        }
    }

    public void StartRace()
    {
        raceStarted = true;
        onRaceStart?.Invoke();

        Debug.Log("APEX RACING START!");
    }

    public void CompleteLap()
    {
        if (!raceStarted || raceFinished)
            return;

        currentLap++;

        if (currentLap > totalLaps)
        {
            FinishRace();
        }
    }

    public void FinishRace()
    {
        raceFinished = true;
        raceStarted = false;

        onRaceFinish?.Invoke();

        Debug.Log("RACE FINISHED!");
    }
}
