using UnityEngine;

public class WesternTown : MonoBehaviour
{
    public GameObject buildingPrefab;
    public int buildingCount = 8;

    void Start()
    {
        for (int i = 0; i < buildingCount; i++)
        {
            float x = (i % 2 == 0) ? -10 : 10;
            float z = (i / 2) * 12;

            GameObject building = GameObject.CreatePrimitive(
                PrimitiveType.Cube
            );

            building.transform.position = new Vector3(x, 2, z);
            building.transform.localScale = new Vector3(6, 4, 5);

            building.GetComponent<Renderer>().material.color =
                new Color(0.45f, 0.25f, 0.12f);
        }
    }
}
