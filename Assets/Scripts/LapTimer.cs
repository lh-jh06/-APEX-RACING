
using UnityEngine;

public class LapTimer : MonoBehaviour
{
    public float currentLapTime = 0f;
    public float bestLapTime = Mathf.Infinity;

    public bool timerRunning = false;

    void Update()
    {
        if (timerRunning)
        {
            currentLapTime += Time.deltaTime;
        }
    }

    public void StartLap()
    {
        currentLapTime = 0f;
        timerRunning = true;
    }

    public void FinishLap()
    {
        if (!timerRunning)
            return;

        timerRunning = false;

        if (currentLapTime < bestLapTime)
        {
            bestLapTime = currentLapTime;
            Debug.Log("NEW BEST LAP: " + bestLapTime.ToString("F2"));
        }
        else
        {
            Debug.Log("LAP TIME: " + currentLapTime.ToString("F2"));
        }
    }

    public void ResetTimer()
    {
        currentLapTime = 0f;
        timerRunning = false;
    }
}
