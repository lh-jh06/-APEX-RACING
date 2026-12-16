
using UnityEngine;

public class AutomaticTransmission : MonoBehaviour
{
    public int currentGear = 1;

    public float[] gearRatios =
    {
        3.80f,
        2.60f,
        1.90f,
        1.50f,
        1.20f,
        1.00f,
        0.82f
    };

    public float shiftUpRPM = 6500f;
    public float shiftDownRPM = 2200f;

    public float engineRPM = 1000f;

    public int GearCount => gearRatios.Length;

    public void UpdateTransmission(float speed, float throttle)
    {
        engineRPM = Mathf.Lerp(
            1000f,
            7000f,
            throttle
        );

        if (engineRPM > shiftUpRPM && currentGear < GearCount)
        {
            currentGear++;
        }
        else if (engineRPM < shiftDownRPM && currentGear > 1)
        {
            currentGear--;
        }

        engineRPM = Mathf.Clamp(engineRPM, 1000f, 7000f);
    }
}
