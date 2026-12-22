using UnityEngine;

public class NPC_Interactable : World_Target
{
    [SerializeField] string greeting="Welcome to Juniper!";
    public override string Prompt => string.IsNullOrEmpty(prompt) ? "Talk to "+Label : prompt;
    protected override void OnUse(Player_Interaction player) => player.Notify(Label+" — "+greeting);
}
