using UnityEngine;

public class NPCController : MonoBehaviour
{
    public string npcName = "Cowboy";
    public float walkSpeed = 1f;

    private Vector3 startPosition;

    void Start()
    {
        startPosition = transform.position;
    }

    void Update()
    {
        float movement = Mathf.Sin(Time.time) * walkSpeed;

        transform.position = startPosition +
            new Vector3(movement, 0, 0);
    }

    public void Talk()
    {
        Debug.Log(npcName + ": Howdy, partner!");
    }
}
