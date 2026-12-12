using System.Collections;
using UnityEngine;
public class SurvivalGameManager : MonoBehaviour
{
    public static SurvivalGameManager Instance { get; private set; }
    public SurvivalInventory Inventory { get; private set; }
    public Transform Player { get; private set; }
    public Transform Raft { get; private set; }
    public float Hunger { get; private set; }=100;
    public float Thirst { get; private set; }=100;
    float spawnTimer;
    bool introFinished;
    void Awake()
    {
        if(Instance!=null&&Instance!=this){Destroy(gameObject);return;}
        Instance=this;Inventory=gameObject.AddComponent<SurvivalInventory>();
    }
    IEnumerator Start()
    {
        while (Player == null || Raft == null)
        {
            var playerObject = GameObject.Find("Survivor");
            var raftObject = GameObject.Find("Player Raft");
            Player = playerObject ? playerObject.transform : null;
            Raft = raftObject ? raftObject.transform : null;
            if (Player == null || Raft == null) yield return null;
        }
        if(Player){var control=Player.GetComponent<ThirdPersonRaftController>();if(control)control.SetCamera(Camera.main?Camera.main.transform:null);}
        if(Camera.main)
        {
            var follow=Camera.main.gameObject.AddComponent<FollowCamera>();
            var ship=GameObject.Find("Sinking Ship");
            follow.target=ship?ship.transform:Player;
            Invoke(nameof(SwitchCameraToPlayer),6.5f);
        }
        var rod=gameObject.AddComponent<FishingLoot>();rod.Configure(Inventory,Raft);
        var hud=new GameObject("Survival HUD").AddComponent<SurvivalHUD>();hud.Configure(this,rod);
        Invoke(nameof(FinishIntro),7f);
    }
    void FinishIntro(){introFinished=true;}\n    void SwitchCameraToPlayer(){var follow=Camera.main?Camera.main.GetComponent<FollowCamera>():null;if(follow)follow.target=Player;}
    void Update()
    {
        if(!introFinished)return;
        Hunger=Mathf.Max(0,Hunger-Time.deltaTime*.025f);Thirst=Mathf.Max(0,Thirst-Time.deltaTime*.04f);
        spawnTimer+=Time.deltaTime;
        if(spawnTimer>9f){spawnTimer=0;SpawnLoot();}
    }
    void SpawnLoot()
    {
        if(!Raft)return;
        var item=GameObject.CreatePrimitive(PrimitiveType.Cube);item.name="Floating Supply";
        item.transform.position=Raft.position+new Vector3(Random.Range(-16,16),-.45f,Random.Range(14,24));
        item.transform.localScale=new Vector3(.45f,.25f,.45f);
        item.GetComponent<Renderer>().material.color=new Color(.45f,.29f,.13f);
        item.AddComponent<FloatingSupply>().Configure(this,"wood");
    }
    public bool Collect(string id)=>Inventory.Add(id,1);
    public void UseFood(){if(Inventory.Remove("food",1))Hunger=Mathf.Min(100,Hunger+28);}
    public void Drink(){if(Inventory.Remove("water",1))Thirst=Mathf.Min(100,Thirst+35);}
    public bool CraftRaftUpgrade()
    {
        if(!Inventory.Has("wood",3)||!Inventory.Has("scrap",2)||!Raft)return false;
        Inventory.Remove("wood",3);Inventory.Remove("scrap",2);
        var plank=GameObject.CreatePrimitive(PrimitiveType.Cube);
        plank.name="Crafted Raft Reinforcement";plank.transform.SetParent(Raft);
        plank.transform.localPosition=new Vector3(Random.Range(-1.3f,1.3f),.42f,Random.Range(-.8f,.8f));
        plank.transform.localScale=new Vector3(.65f,.16f,.28f);
        plank.GetComponent<Renderer>().material.color=new Color(.48f,.29f,.13f);
        return true;
    }
}