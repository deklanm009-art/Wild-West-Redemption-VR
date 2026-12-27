using UnityEngine;

public class VRPlayerController : MonoBehaviour
{
    public float moveSpeed = 2f;

    void Update()
    {
        float horizontal = OVRInput.Get(OVRInput.Axis2D.PrimaryThumbstick).x;
        float vertical = OVRInput.Get(OVRInput.Axis2D.PrimaryThumbstick).y;

        Vector3 movement = transform.forward * vertical
                         + transform.right * horizontal;

        transform.position += movement * moveSpeed * Time.deltaTime;
    }
}
