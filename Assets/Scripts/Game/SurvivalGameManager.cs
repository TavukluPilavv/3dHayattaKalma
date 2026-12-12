using System.Collections.Generic;
using UnityEngine;

public class SurvivalGameManager : MonoBehaviour
{
    public static SurvivalGameManager Instance { get; private set; }
    public SurvivalInventory Inventory { get; private set; }
    public Transform Player { get; private set; }
    public Transform Raft { get; private set; }
    public float Hunger { get; private set; } = 100;
    public float Thirst { get; private set; } = 100;
    readonly List<GameObject> floatingLoot = new List<GameObject>();
    float spawnTimer;
    bool introFinished;
    void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;
        Inventory = gameObject.AddComponent<SurvivalInventory>();
    }
    void Start()
    {
        Player = GameObject.Find("Survivor")?.transform;
        Raft = GameObject.Find("Player Raft")?.transform;
        if (Player) Player.GetComponent<ThirdPersonRaftController>().SetCamera(Camera.main ? Camera.main.transform : null);
        if (Raft && Camera.main) Camera.main.gameObject.AddComponent<FollowCamera>().target = Player;
        var rod = gameObject.AddComponent<FishingLoot>();
        rod.Configure(Inventory, Raft);
        var hud = new GameObject("Survival HUD").AddComponent<SurvivalHUD>();
        hud.Configure(this, rod);
        Invoke(nameof(FinishIntro), 7f);
    }
    void FinishIntro() { introFinished = true; }
    void Update()
    {
        if (!introFinished) return;
        Hunger = Mathf.Max(0, Hunger - Time.deltaTime * 0.025f);
        Thirst = Mathf.Max(0, Thirst - Time.deltaTime * 0.04f);
        spawnTimer += Time.deltaTime;
        if (spawnTimer > 9f && floatingLoot.Count < 8) { spawnTimer = 0; SpawnLoot(); }
    }
    void SpawnLoot()
    {
        if (!Raft) return;
        var item = GameObject.CreatePrimitive(PrimitiveType.Cube);
        item.name = "Floating Supply";
        item.transform.position = Raft.position + new Vector3(Random.Range(-16,16), -0.45f, Random.Range(14,24));
        item.transform.localScale = new Vector3(0.45f,0.25f,0.45f);
        item.GetComponent<Renderer>().material.color = new Color(0.45f,0.29f,0.13f);
        item.AddComponent<FloatingSupply>().Configure(this, "wood");
        floatingLoot.Add(item);
    }
    public bool Collect(string id) => Inventory.Add(id, 1);
    public void UseFood() { if (Inventory.Remove("food",1)) Hunger = Mathf.Min(100,Hunger+28); }
    public void Drink() { if (Inventory.Remove("water",1)) Thirst = Mathf.Min(100,Thirst+35); }
}
