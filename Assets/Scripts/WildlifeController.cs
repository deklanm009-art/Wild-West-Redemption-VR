using UnityEngine;

public class WildlifeController : MonoBehaviour
{
    public float speed = 2f;
    public float wanderDistance = 5f;

    private Vector3 target;

    void Start()
    {
        SetNewTarget();
    }

    void Update()
    {
        transform.position = Vector3.MoveTowards(
            transform.position,
            target,
            speed * Time.deltaTime
        );

        if (Vector3.Distance(transform.position, target) < 0.5f)
        {
            SetNewTarget();
        }
    }

    void SetNewTarget()
    {
        target = transform.position + new Vector3(
            Random.Range(-wanderDistance, wanderDistance),
            0,
            Random.Range(-wanderDistance, wanderDistance)
        );
    }
}
