
using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class VehicleAudio : MonoBehaviour
{
    public AudioSource engineAudio;

    public float idlePitch = 0.8f;
    public float maxPitch = 2.0f;

    public float throttle;

    void Start()
    {
        if (engineAudio == null)
            engineAudio = GetComponent<AudioSource>();

        engineAudio.loop = true;
        engineAudio.Play();
    }

    void Update()
    {
        engineAudio.pitch = Mathf.Lerp(
            idlePitch,
            maxPitch,
            Mathf.Clamp01(throttle)
        );
    }

    public void SetThrottle(float value)
    {
        throttle = Mathf.Clamp01(value);
    }
}
