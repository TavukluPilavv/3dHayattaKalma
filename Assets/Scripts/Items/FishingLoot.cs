using UnityEngine;
public class FishingLoot : MonoBehaviour
{
    SurvivalInventory inventory;Transform raft;GameObject bait;string item="plastic";bool pulling,ready;
    public bool IsReadyToCollect=>ready;
    public void Configure(SurvivalInventory bag,Transform raftTransform){inventory=bag;raft=raftTransform;}
    public void CastFishingLine()
    {
        if(pulling||ready||!raft)return;
        item=new[]{"plastic","wood","scrap","food","water"}[Random.Range(0,5)];
        bait=GameObject.CreatePrimitive(PrimitiveType.Sphere);bait.name="Fishing Supply";
        bait.transform.position=raft.position+new Vector3(0,-.5f,8);bait.transform.localScale=Vector3.one*.35f;
        bait.GetComponent<Renderer>().material.color=new Color(.75f,.55f,.2f);pulling=true;
    }
    void Update()
    {
        if(!pulling||!bait||!raft)return;
        bait.transform.position=Vector3.MoveTowards(bait.transform.position,raft.position+Vector3.forward*2,2.1f*Time.deltaTime);
        if(Vector3.Distance(bait.transform.position,raft.position)<2.3f){pulling=false;ready=true;}
    }
    public void Collect()
    {
        if(!ready||!inventory)return;
        if(inventory.Add(item,1)){if(bait)Destroy(bait);bait=null;ready=false;}
    }
}