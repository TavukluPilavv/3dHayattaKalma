using UnityEngine;
public class ShipSinkingSequence : MonoBehaviour
{
    [SerializeField] float delay=1.2f,duration=6f;
    Vector3 startPosition;Quaternion startRotation;float elapsed;
    void Start(){startPosition=transform.position;startRotation=transform.rotation;}
    void Update()
    {
        elapsed+=Time.deltaTime;
        if(elapsed<delay)return;
        float t=Mathf.Clamp01((elapsed-delay)/duration);
        transform.position=startPosition+Vector3.down*(t*3.2f)+Vector3.right*(Mathf.Sin(t*4f)*.35f);
        transform.rotation=startRotation*Quaternion.Euler(t*13f,0,t*17f);
    }
}