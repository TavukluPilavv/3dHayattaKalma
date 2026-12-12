using UnityEngine;
public class StormWeather : MonoBehaviour
{
    Light flashLight;
    float nextFlash;
    void Start()
    {
        var go = new GameObject("Distant Lightning");
        flashLight = go.AddComponent<Light>();
        flashLight.type = LightType.Directional;
        flashLight.color = new Color(0.65f,0.82f,1f);
        flashLight.intensity = 0;
        flashLight.transform.rotation = Quaternion.Euler(35,120,0);
        nextFlash = Time.time + Random.Range(3f,8f);
    }
    void Update()
    {
        if (!flashLight) return;
        if (Time.time > nextFlash)
        {
            flashLight.intensity = Random.Range(2f,5f);
            nextFlash = Time.time + Random.Range(4f,11f);
        }
        else flashLight.intensity = Mathf.MoveTowards(flashLight.intensity,0,Time.deltaTime*9f);
    }
}
