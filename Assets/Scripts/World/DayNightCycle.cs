using UnityEngine;

public class DayNightCycle : MonoBehaviour
{
    [SerializeField] Light sun;
    [SerializeField] float fullDaySeconds = 900f;
    [SerializeField] Gradient ambientLight;
    [Range(0f, 1f)] public float timeOfDay = 0.35f;

    void Update()
    {
        timeOfDay = Mathf.Repeat(timeOfDay + Time.deltaTime / Mathf.Max(1f, fullDaySeconds), 1f);
        float angle = timeOfDay * 360f - 90f;
        if (sun) sun.transform.rotation = Quaternion.Euler(angle, 170f, 0f);
        if (ambientLight != null && ambientLight.colorKeys.Length > 0)
            RenderSettings.ambientLight = ambientLight.Evaluate(timeOfDay);
    }
}
