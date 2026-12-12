using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class ThirdPersonRaftController : MonoBehaviour
{
    [SerializeField] float moveSpeed = 3.5f;
    [SerializeField] float turnSpeed = 540f;
    [SerializeField] Transform cameraTransform;
    CharacterController controller;
    Vector2 mobileMove;

    void Awake() => controller = GetComponent<CharacterController>();

    public void SetMobileMove(Vector2 value) => mobileMove = Vector2.ClampMagnitude(value, 1f);

    void Update()
    {
        Vector2 input = mobileMove;
#if UNITY_EDITOR || UNITY_STANDALONE
        input = new Vector2(Input.GetAxisRaw("Horizontal"), Input.GetAxisRaw("Vertical"));
#endif
        Vector3 forward = cameraTransform ? Vector3.ProjectOnPlane(cameraTransform.forward, Vector3.up).normalized : Vector3.forward;
        Vector3 right = cameraTransform ? Vector3.ProjectOnPlane(cameraTransform.right, Vector3.up).normalized : Vector3.right;
        Vector3 direction = Vector3.ClampMagnitude(forward * input.y + right * input.x, 1f);
        if (direction.sqrMagnitude > 0.001f)
        {
            transform.rotation = Quaternion.RotateTowards(transform.rotation, Quaternion.LookRotation(direction), turnSpeed * Time.deltaTime);
        }
        controller.Move((direction * moveSpeed + Physics.gravity) * Time.deltaTime);
    }
}
