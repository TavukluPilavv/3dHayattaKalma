using UnityEngine;
public class ThirdPersonRaftController : MonoBehaviour
{
    [SerializeField] float speed=3.2f,turnSpeed=520f;
    Transform cameraTransform; CharacterController controller; Vector2 mobileInput;
    void Awake(){controller=GetComponent<CharacterController>();}
    public void SetCamera(Transform value){cameraTransform=value;}
    public void SetMobileMove(Vector2 value){mobileInput=Vector2.ClampMagnitude(value,1);}
    void Update()
    {
        Vector2 input=mobileInput;
#if UNITY_EDITOR || UNITY_STANDALONE
        input=new Vector2(Input.GetAxisRaw("Horizontal"),Input.GetAxisRaw("Vertical"));
#endif
        Vector3 f=cameraTransform?Vector3.ProjectOnPlane(cameraTransform.forward,Vector3.up).normalized:Vector3.forward;
        Vector3 r=cameraTransform?Vector3.ProjectOnPlane(cameraTransform.right,Vector3.up).normalized:Vector3.right;
        Vector3 d=Vector3.ClampMagnitude(f*input.y+r*input.x,1);
        if(d.sqrMagnitude>.001f)transform.rotation=Quaternion.RotateTowards(transform.rotation,Quaternion.LookRotation(d),turnSpeed*Time.deltaTime);
        if(controller)controller.Move((d*speed+Physics.gravity)*Time.deltaTime);
    }
}