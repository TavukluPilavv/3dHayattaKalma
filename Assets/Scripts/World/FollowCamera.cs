using UnityEngine;
public class FollowCamera : MonoBehaviour
{
    public Transform target;
    [SerializeField] Vector3 offset = new Vector3(0, 5.2f, -7.5f);
    [SerializeField] float smooth = 7f;
    void LateUpdate()
    {
        if (!target) return;
        Vector3 wanted = target.position + target.TransformDirection(offset);
        transform.position = Vector3.Lerp(transform.position, wanted, Time.deltaTime * smooth);
        transform.LookAt(target.position + Vector3.up * 1.2f);
    }
}
