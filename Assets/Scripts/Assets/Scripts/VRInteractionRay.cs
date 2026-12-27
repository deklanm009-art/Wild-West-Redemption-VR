
using UnityEngine;

public class VRInteractionRay : MonoBehaviour
{
    public float interactionDistance = 3f;
    public Transform controllerRay;

    public void Interact()
    {
        if (controllerRay == null) return;

        RaycastHit hit;

        if (Physics.Raycast(
            controllerRay.position,
            controllerRay.forward,
            out hit,
            interactionDistance))
        {
            Debug.Log("Interacting with: " + hit.collider.name);

            hit.collider.SendMessage(
                "OnInteract",
                SendMessageOptions.DontRequireReceiver
            );
        }
    }
}

