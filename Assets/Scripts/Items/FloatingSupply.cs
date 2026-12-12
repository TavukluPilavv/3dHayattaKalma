using UnityEngine;
public class FloatingSupply : MonoBehaviour
{
    SurvivalGameManager manager; string itemId;
    public void Configure(SurvivalGameManager owner,string id){manager=owner;itemId=id;}
    void Update()
    {
        transform.position+=Vector3.back*Time.deltaTime*.45f;
        transform.Rotate(15*Time.deltaTime,25*Time.deltaTime,10*Time.deltaTime);
        if(manager&&manager.Raft&&Vector3.Distance(transform.position,manager.Raft.position)<2.4f){manager.Collect(itemId);Destroy(gameObject);}
    }
}