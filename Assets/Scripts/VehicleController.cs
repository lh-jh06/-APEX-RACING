
using UnityEngine;

public class VehicleController : MonoBehaviour
{
    [Header("Vehicle Settings")]
    public float motorPower = 800f;
    public float brakePower = 2500f;
    public float maxSteerAngle = 30f;
    public float maxSpeed = 280f;

    [Header("Wheel Colliders")]
    public WheelCollider frontLeft;
    public WheelCollider frontRight;
    public WheelCollider rearLeft;
    public WheelCollider rearRight;

    [Header("Mobile Controls")]
    public float throttleInput;
    public float brakeInput;
    public float steeringInput;

    private Rigidbody rb;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        rb.mass = 1500f;
    }

    void FixedUpdate()
    {
        if (rb == null) return;

        float speed = rb.linearVelocity.magnitude * 3.6f;

        float motor = throttleInput * motorPower;
        float brake = brakeInput * brakePower;

        if (speed < maxSpeed)
        {
            rearLeft.motorTorque = motor;
            rearRight.motorTorque = motor;
        }
        else
        {
            rearLeft.motorTorque = 0f;
            rearRight.motorTorque = 0f;
        }

        frontLeft.steerAngle = steeringInput * maxSteerAngle;
        frontRight.steerAngle = steeringInput * maxSteerAngle;

        frontLeft.brakeTorque = brake;
        frontRight.brakeTorque = brake;
        rearLeft.brakeTorque = brake;
        rearRight.brakeTorque = brake;
    }

    public void SetThrottle(float value)
    {
        throttleInput = Mathf.Clamp01(value);
    }

    public void SetBrake(float value)
    {
        brakeInput = Mathf.Clamp01(value);
    }

    public void SetSteering(float value)
    {
        steeringInput = Mathf.Clamp(value, -1f, 1f);
    }
}
