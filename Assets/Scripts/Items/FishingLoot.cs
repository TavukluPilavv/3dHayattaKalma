using UnityEngine;

public class FishingLoot : MonoBehaviour
{
    [SerializeField] SurvivalInventory inventory;
    [SerializeField] Transform lootSpawnPoint;
    [SerializeField] float pullSpeed = 2.2f;
    [SerializeField] float catchDistance = 1.1f;
    [SerializeField] string[] possibleLoot = { "wood", "plastic", "scrap", "leaf" };
    [SerializeField] GameObject lootVisualPrefab;
    GameObject currentLoot;
    string currentItem;
    bool isPulling;
    bool readyToCollect;

    public bool IsReadyToCollect => readyToCollect;

    public void CastFishingLine()
    {
        if (isPulling || readyToCollect || !lootSpawnPoint || possibleLoot.Length == 0) return;
        currentItem = possibleLoot[Random.Range(0, possibleLoot.Length)];
        Vector3 start = lootSpawnPoint.position + Vector3.down * 5f + lootSpawnPoint.forward * 7f;
        currentLoot = lootVisualPrefab ? Instantiate(lootVisualPrefab, start, Quaternion.identity) : GameObject.CreatePrimitive(PrimitiveType.Cube);
        if (!lootVisualPrefab) currentLoot.transform.position = start;
        isPulling = true;
    }

    void Update()
    {
        if (!isPulling || !currentLoot) return;
        currentLoot.transform.position = Vector3.MoveTowards(currentLoot.transform.position, lootSpawnPoint.position, pullSpeed * Time.deltaTime);
        if (Vector3.Distance(currentLoot.transform.position, lootSpawnPoint.position) <= catchDistance)
        {
            isPulling = false;
            readyToCollect = true;
        }
    }

    public void Collect()
    {
        if (!readyToCollect || !inventory) return;
        if (inventory.Add(currentItem))
        {
            if (currentLoot) Destroy(currentLoot);
            currentLoot = null;
            readyToCollect = false;
        }
    }
}
