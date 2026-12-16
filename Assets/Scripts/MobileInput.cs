
using UnityEngine;

public class MobileInput : MonoBehaviour
{
    public VehicleController vehicle;

    public void AccelerateDown()
    {
        vehicle.SetThrottle(1f);
    }

    public void AccelerateUp()
    {
        vehicle.SetThrottle(0f);
    }

    public void BrakeDown()
    {
        vehicle.SetBrake(1f);
    }

    public void BrakeUp()
    {
        vehicle.SetBrake(0f);
    }

    public void SteerLeft()
    {
        vehicle.SetSteering(-1f);
    }

    public void SteerRight()
    {
        vehicle.SetSteering(1f);
    }

    public void SteerRelease()
    {
        vehicle.SetSteering(0f);
    }
}
