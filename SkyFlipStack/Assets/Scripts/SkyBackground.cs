using UnityEngine;

public class SkyBackground : MonoBehaviour
{
    public Gradient skyGradient;
    public float dayDuration = 60f;
    private Camera mainCamera;
    private float timeOfDay = 0;

    void Start()
    {
        mainCamera = GetComponent<Camera>();
    }

    void Update()
    {
        timeOfDay += Time.deltaTime / dayDuration;
        if (timeOfDay > 1) timeOfDay = 0;

        mainCamera.backgroundColor = skyGradient.Evaluate(timeOfDay);
    }
}