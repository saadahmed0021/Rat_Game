using UnityEngine;
using UnityEngine.Events;

public sealed class Restaurant_Owner : NPC_Interactable
{
    public Restaurant_Data restaurant;
    public Delivery_Manager manager;
    public UnityEvent onTalk=new(),onAccepted=new(),onCompleted=new(),onDeclined=new();
    public override string Prompt => manager.CanDeliver(this) ? manager.Active.DeliveryPrompt : base.Prompt;
    protected override void OnUse(Player_Interaction player)
    {
        onTalk.Invoke();
        manager.Talk(this);
    }
}
