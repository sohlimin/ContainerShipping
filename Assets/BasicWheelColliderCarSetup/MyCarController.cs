using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MyCarController : MonoBehaviour
{
    public List<AxleInfo> axleInfos;  /* created a public list of axle infos for the information about each individual axle */
    public float maxMotorTorque; /* declared a public variable named maxMotorTorque, and define it as the maximum torque the motor can apply to wheel */
    public float maxSteeringAngle; /* declared a public variable named maxSteeringAngle, and define it as the maximum steer angle the wheel can have */
    public void ApplyLocalPositionToVisuals(WheelCollider collider) // finds the corresponding visual wheel, correctly applies the transform
    {
        if (collider.transform.childCount == 0)
        {
            return;
        }
        Transform visualWheel = collider.transform.GetChild(0);
        Vector3 position;
        Quaternion rotation;
        collider.GetWorldPose(out position, out rotation);

        visualWheel.transform.position = position;
        visualWheel.transform.rotation = rotation;
    }
    public void FixedUpdate()
    {
        int defaultAcceleration = 1;
        int defaultDirection;
        if (Input.GetKey(KeyCode.Space))
        {
            defaultDirection = 1;
        }
        else
        {
            defaultDirection = -1;
        }
        float motor = maxMotorTorque * (defaultAcceleration); /* declared a variable named motor, then assigned it the value in maxMotorTorque. Up or Down arrow key input */
        float steering = maxSteeringAngle * (defaultDirection);  /* declared a variable named steering, then assigned it the value in maxSteeringAngle. Left or Right arrow key input */

        foreach (AxleInfo axleInfo in axleInfos)
        {
            if (axleInfo.steering) // if the serializable bool steering ( under variable axleInfo) is true or ticked
            {
                axleInfo.leftWheel.steerAngle = steering;
                axleInfo.rightWheel.steerAngle = steering;  // we assign the float value in variable steering to steerAngle (of whichever Wheel Collider accessed from leftWheel under variable axleInfo)
            }
            if (axleInfo.motor)
            {
                axleInfo.leftWheel.motorTorque = motor;
                axleInfo.rightWheel.motorTorque = motor;
            }
            ApplyLocalPositionToVisuals(axleInfo.leftWheel);
            ApplyLocalPositionToVisuals(axleInfo.rightWheel);
        }
    }
}

[System.Serializable]
public class AxleInfo
{
    public WheelCollider leftWheel;
    public WheelCollider rightWheel;
    public bool motor;
    public bool steering;
}