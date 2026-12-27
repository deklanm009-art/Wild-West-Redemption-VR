using UnityEngine;

public class TrainController : MonoBehaviour
{
    public float speed = 5f;
    public bool isMoving = true;

    void Update()
    {
        if (isMoving)
        {
            transform.Translate(
                Vector3.forward * speed * Time.deltaTime
            );
        }
    }

    public void StopTrain()
    {
        isMoving = false;
    }

    public void StartTrain()
    {
        isMoving = true;
    }
}
