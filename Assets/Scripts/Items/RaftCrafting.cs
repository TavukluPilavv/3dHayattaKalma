using System;
using UnityEngine;

[Serializable]
public class CraftRequirement
{
    public string itemId;
    public int amount = 1;
}

[CreateAssetMenu(menuName = "3D Hayatta Kalma/Tarif")]
public class CraftRecipe : ScriptableObject
{
    public string resultItemId;
    public int resultAmount = 1;
    public CraftRequirement[] requirements;
}

public class RaftCrafting : MonoBehaviour
{
    [SerializeField] SurvivalInventory inventory;

    public bool CanCraft(CraftRecipe recipe)
    {
        if (!inventory || !recipe || recipe.requirements == null) return false;
        foreach (var requirement in recipe.requirements)
            if (!inventory.Has(requirement.itemId, requirement.amount)) return false;
        return true;
    }

    public bool Craft(CraftRecipe recipe)
    {
        if (!CanCraft(recipe)) return false;
        foreach (var requirement in recipe.requirements)
            inventory.Remove(requirement.itemId, requirement.amount);
        return inventory.Add(recipe.resultItemId, recipe.resultAmount);
    }
}
