using UnityEngine;
public class DayNightCycle : MonoBehaviour
{
    public Light sun;
    public float dayLengthSeconds = 720;
    [Range(0,1)] public float timeOfDay = .25f;
    void Update()
    {
        timeOfDay = (timeOfDay + Time.deltaTime / Mathf.Max(30, dayLengthSeconds)) % 1f;
        float angle = timeOfDay * 360f - 90f;
        if (sun)
        {
            sun.transform.rotation = Quaternion.Euler(angle, 28, 0);
            sun.intensity = Mathf.Clamp01(Mathf.Sin(timeOfDay * Mathf.PI)) * 1.25f;
            sun.color = Color.Lerp(new Color(1,.45f,.25f), Color.white, Mathf.Clamp01(Mathf.Sin(timeOfDay*Mathf.PI)*1.5f));
        }
        RenderSettings.ambientLight = Color.Lerp(new Color(.07f,.09f,.2f), new Color(.55f,.58f,.62f),
            Mathf.Clamp01(Mathf.Sin(timeOfDay * Mathf.PI)));
    }
}
