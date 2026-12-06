using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class MetroCityPlayer : MonoBehaviour
{
    public float moveSpeed = 5.5f, sprintSpeed = 8f, gravity = -20f, turnSpeed = 12f;
    public Transform cameraTransform;
    CharacterController controller;
    Vector3 verticalVelocity;

    void Awake() { controller = GetComponent<CharacterController>(); }
    void Update()
    {
        float h = Input.GetAxis("Horizontal"), v = Input.GetAxis("Vertical");
        Vector3 forward = cameraTransform ? cameraTransform.forward : Vector3.forward;
        Vector3 right = cameraTransform ? cameraTransform.right : Vector3.right;
        forward.y = 0; right.y = 0; forward.Normalize(); right.Normalize();
        Vector3 move = Vector3.ClampMagnitude(forward * v + right * h, 1f);
        float speed = Input.GetKey(KeyCode.LeftShift) ? sprintSpeed : moveSpeed;
        controller.Move(move * speed * Time.deltaTime);
        if (move.sqrMagnitude > 0.01f)
            transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(move), turnSpeed * Time.deltaTime);
        if (controller.isGrounded && verticalVelocity.y < 0) verticalVelocity.y = -2f;
        verticalVelocity.y += gravity * Time.deltaTime;
        controller.Move(verticalVelocity * Time.deltaTime);
    }
}
