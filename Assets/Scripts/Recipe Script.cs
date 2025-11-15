using System.Collections.Generic;
using UnityEngine;

public class RecipeScript : MonoBehaviour
{
    [Header("Recipe")]
    public List<string> Recipe = new List<string>();
    public string Item;

    [Header("Sprites")]
    public Sprite[] itemSprites = new Sprite [4];

    [Header("Count")]
    public int[] itemCounts = new int[4];

    [Header("Damage amount")]
    public int damageAmt = 0;

    private void Awake()
    {
        Item = gameObject.name;
        if(Recipe.Count == 0 )
        {
            Debug.LogWarning($"{gameObject.name} recipe is null");
        }
        itemCounts[3] = damageAmt;
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (Recipe.Count == 0)
        {
            Debug.LogWarning($"{gameObject.name} recipe is null");
        }
    }

    public void SendIngredients()
    {
        Crafting.CrafterRecipe = Recipe;
        print("sending");
        Crafting.TakeRecipe(Item, itemSprites[0], itemCounts[0], itemSprites[1], itemCounts[1], itemSprites[2], itemCounts[2], itemSprites[3], itemCounts[3]);
        Crafting.damageAmt = damageAmt;
    }
}
