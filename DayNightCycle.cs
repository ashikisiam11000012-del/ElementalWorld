using UnityEngine;

public class DayNightCycle : MonoBehaviour
{
    public Light sun;
    public float secondsPerDay = 600f;
    [Range(0, 1)] public float timeOfDay = .28f;
    public Gradient ambientColor;
    public Gradient sunColor;

    void Update()
    {
        timeOfDay = (timeOfDay + Time.deltaTime / Mathf.Max(1, secondsPerDay)) % 1f;
        float angle = timeOfDay * 360f - 90f;
        if (sun)
        {
            sun.transform.rotation = Quaternion.Euler(angle,  azimuth(), 0);
            sun.color = sunColor.Evaluate(timeOfDay);
            sun.intensity = Mathf.Clamp01(Mathf.Sin(timeOfDay * Mathf.PI)) * 1.2f;
        }
        RenderSettings.ambientLight = ambientColor.Evaluate(timeOfDay);
    }

    float azimuth() => 25f;
}
