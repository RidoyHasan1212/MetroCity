using UnityEngine;

public class MetroCityVehicle : MonoBehaviour
{
    public float acceleration = 18f, maxSpeed = 22f, steering = 85f, drag = 3f;
    float speed;
    void Update()
    {
        float throttle = Input.GetAxis("Vertical");
        float steer = Input.GetAxis("Horizontal");
        speed += throttle * acceleration * Time.deltaTime;
        speed = Mathf.Clamp(speed, -maxSpeed * .45f, maxSpeed);
        if (Mathf.Abs(throttle) < .05f) speed = Mathf.MoveTowards(speed, 0, drag * Time.deltaTime);
        transform.Rotate(0, steer * steering * Mathf.Clamp01(Mathf.Abs(speed) / 5f) * Time.deltaTime * Mathf.Sign(speed == 0 ? 1 : speed), 0);
        transform.position += transform.forward * speed * Time.deltaTime;
    }
}
