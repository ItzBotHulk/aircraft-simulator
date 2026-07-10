
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class AirplaneController : MonoBehaviour
{
    [SerializeField]
    private List<AeroSurface> controlSurfaces = new List<AeroSurface>();

    [SerializeField]
    private List<WheelCollider> wheels = new List<WheelCollider>();

    [SerializeField]
    private float rollControlSensitivity = 0.2f;

    [SerializeField]
    private float pitchControlSensitivity = 0.2f;

    [SerializeField]
    private float yawControlSensitivity = 0.2f;

    [Range(-1f, 1f)]
    public float Pitch;

    [Range(-1f, 1f)]
    public float Yaw;

    [Range(-1f, 1f)]
    public float Roll;

    [Range(0f, 1f)]
    public float Flap;

    [SerializeField]
    private Text displayText;

    private float thrustPercent;
    private float brakesTorque;

    private AircraftPhysics aircraftPhysics;
    private Rigidbody rb;

    private void Start()
    {
        aircraftPhysics = GetComponent<AircraftPhysics>();
        rb = GetComponent<Rigidbody>();
    }

    private void Update()
    {
        Pitch = Input.GetAxis("Vertical");
        Roll = Input.GetAxis("Horizontal");
        Yaw = Input.GetAxis("Yaw");

        if (Input.GetKeyDown(KeyCode.Space))
        {
            thrustPercent = thrustPercent > 0f ? 0f : 1f;
        }

        if (Input.GetKeyDown(KeyCode.F))
        {
            Flap = Flap > 0f ? 0f : 0.3f;
        }

        if (Input.GetKeyDown(KeyCode.B))
        {
            brakesTorque = brakesTorque > 0f ? 0f : 100f;
        }

        if (displayText != null && rb != null)
        {
            displayText.text =
                "V: " + ((int)rb.linearVelocity.magnitude).ToString("D3") + " m/s\n" +
                "A: " + ((int)transform.position.y).ToString("D4") + " m\n" +
                "T: " + ((int)(thrustPercent * 100)) + "%\n" +
                (brakesTorque > 0 ? "B: ON" : "B: OFF");
        }
    }

    private void FixedUpdate()
    {
        SetControlSurfecesAngles(Pitch, Roll, Yaw, Flap);

        if (aircraftPhysics != null)
        {
            aircraftPhysics.SetThrustPercent(thrustPercent);
        }

        foreach (WheelCollider wheel in wheels)
        {
            if (wheel == null)
                continue;

            wheel.brakeTorque = brakesTorque;

            // Keeps WheelCollider awake
            wheel.motorTorque = 0.01f;
        }
    }

    public void SetControlSurfecesAngles(float pitch, float roll, float yaw, float flap)
    {
        foreach (AeroSurface surface in controlSurfaces)
        {
            if (surface == null || !surface.IsControlSurface)
                continue;

            switch (surface.InputType)
            {
                case ControlInputType.Pitch:
                    surface.SetFlapAngle(pitch * pitchControlSensitivity * surface.InputMultiplyer);
                    break;

                case ControlInputType.Roll:
                    surface.SetFlapAngle(roll * rollControlSensitivity * surface.InputMultiplyer);
                    break;

                case ControlInputType.Yaw:
                    surface.SetFlapAngle(yaw * yawControlSensitivity * surface.InputMultiplyer);
                    break;

                case ControlInputType.Flap:
                    surface.SetFlapAngle(flap * surface.InputMultiplyer);
                    break;
            }
        }
    }

    private void OnDrawGizmos()
    {
        if (!Application.isPlaying)
        {
            SetControlSurfecesAngles(Pitch, Roll, Yaw, Flap);
        }
    }
}