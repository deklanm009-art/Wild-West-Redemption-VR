
using UnityEngine;

public class WesternWeather : MonoBehaviour
{
    public ParticleSystem rain;
    public ParticleSystem snow;
    public GameObject fog;

    public void SetRain()
    {
        if (rain != null) rain.Play();
        if (snow != null) snow.Stop();
        Debug.Log("Rain started!");
    }

    public void SetSnow()
    {
        if (snow != null) snow.Play();
        if (rain != null) rain.Stop();
        Debug.Log("Snow started!");
    }

    public void SetClear()
    {
        if (rain != null) rain.Stop();
        if (snow != null) snow.Stop();
        if (fog != null) fog.SetActive(false);
        Debug.Log("Weather cleared!");
    }

    public void SetFog()
    {
        if (fog != null) fog.SetActive(true);
        Debug.Log("Fog started!");
    }
}
