using UnityEngine;
public class WorldWeather : MonoBehaviour
{
    public ParticleSystem rain;
    public float changeEvery = 90;
    float timer;
    void Update()
    {
        timer += Time.deltaTime;
        if (timer < changeEvery) return;
        timer = 0;
        if (rain)
        {
            if (Random.value > .45f) { if (!rain.isPlaying) rain.Play(); }
            else rain.Stop();
        }
    }
}
