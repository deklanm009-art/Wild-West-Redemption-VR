using UnityEngine;

public class DayNightCycle : MonoBehaviour
{
    public Light sun;
    public float dayLength = 300f;

    private float time;

    void Update()
    {
        time += Time.deltaTime / dayLength;

        float angle = time * 360f;

        if (sun != null)
        {
            sun.transform.rotation =
                Quaternion.Euler(angle - 90f, 170f, 0f);

            sun.intensity = Mathf.Clamp01(
                Mathf.Sin(angle * Mathf.Deg2Rad)
            );
        }
    }
}
