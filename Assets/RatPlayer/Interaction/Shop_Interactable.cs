using UnityEngine;

public enum Shop_Category { Restaurant, Clothing, Shoes, Grocery, Cheese, Backpack, Ride }
public sealed class Shop_Interactable : World_Target
{
    [SerializeField] Shop_Category category;
    [SerializeField] GameObject panel;
    public Shop_Category Category => category;
    public override string Prompt => string.IsNullOrEmpty(prompt) ? "Enter "+Label : prompt;
    protected override void OnUse(Player_Interaction player)
    {
        if(panel) panel.SetActive(true);
        else player.Notify(Label);
    }
}
