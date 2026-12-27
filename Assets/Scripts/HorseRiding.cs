
using UnityEngine;

public class HorseRiding : MonoBehaviour
{
    public Transform riderPosition;
    public float horseSpeed = 8f;

    private bool isMounted = false;
    private Transform player;

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.E))
        {
            if (!isMounted)
                MountHorse();
            else
                DismountHorse();
        }

        if (isMounted)
        {
            float move = Input.GetAxis("Vertical");
            transform.Translate(Vector3.forward * move * horseSpeed * Time.deltaTime);
        }
    }

    void MountHorse()
    {
        player = GameObject.FindGameObjectWithTag("Player").transform;
        player.SetParent(riderPosition);
        player.localPosition = Vector3.zero;
        isMounted = true;
    }

    void DismountHorse()
    {
        player.SetParent(null);
        isMounted = false;
    }
}
