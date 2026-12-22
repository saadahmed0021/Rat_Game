using UnityEngine;

[DefaultExecutionOrder(-30)]
public sealed class Backpack_Controller : MonoBehaviour
{
    [SerializeField] Backpack_Data startingPack;
    [SerializeField] SkinnedMeshRenderer wornPack;
    [SerializeField] Backpack_UI display;
    [SerializeField] Pickup_Animation pickup;
    Player_Interaction player;
    Rat_Controller rat;
    Rat_Movement motor;
    Carryable_Object pending;
    [SerializeField] Food_Spawn_Manager world;
    Food_Instance reservation;
    bool transferring;
    public Backpack_Inventory Inventory {get;private set;}
    public int Selected {get;private set;}
    public Food_Item_Data Item => Inventory?[Selected];
    public bool Busy => transferring || pending;
    public bool Open => display && display.Open;
    void Awake()
    {
        player=GetComponent<Player_Interaction>();
        rat=GetComponent<Rat_Controller>();
        motor=GetComponent<Rat_Movement>();
        if(!startingPack || !display || !player || !rat || !motor)
        {
            Debug.LogError("Incomplete backpack setup",this);
            enabled=false;
            return;
        }
        Inventory=new Backpack_Inventory(startingPack);
        Inventory.Changed+=ContentsChanged;
        display.Initialize();
        Refresh();
    }
    void OnDestroy()
    {
        if(Inventory!=null) Inventory.Changed-=ContentsChanged;
    }
    void OnDisable()
    {
        pending=null;
        if(pickup) pickup.Cancel();
        if(display) display.SetOpen(false);
    }
    void ContentsChanged()
    {
        player.ClearNotice();
        Refresh();
    }
    void Refresh()
    {
        Selected=Mathf.Clamp(Selected,0,Inventory.Capacity-1);
        if(!Item && Inventory.Count>0)
            for(int i=0;i<Inventory.Capacity;i++) if(Inventory[i]) { Selected=i; break; }
        display.Render(Inventory,Selected);
    }
    public void Toggle() => display.SetOpen(!Open);
    public void Cycle(int step)
    {
        Selected=(Selected+step+Inventory.Capacity)%Inventory.Capacity;
        display.Render(Inventory,Selected);
    }
    internal void Collect(Carryable_Object item)
    {
        if(!isActiveAndEnabled || Busy || !item || player.Selected!=item || !player.CanAct) return;
        if(Inventory.Full) { player.Notify("Backpack Full"); return; }
        pending=item;
        reservation=item.Instance;
        if(pickup && pickup.Begin(FinishPickup)) return;
        FinishPickup(true);
    }
    void FinishPickup(bool success)
    {
        var source=pending;
        pending=null;
        var instance=reservation;
        reservation=null;
        if(!success || !source || instance==null || source.Instance!=instance || source.World!=world || !isActiveAndEnabled || !player.CanAct || !player.StillFocused(source)) return;
        var food=source.Food;
        transferring=true;
        try
        {
            if(!Inventory.TryStore(instance,out int index)) { player.Notify("Backpack Full"); return; }
            world.Release(source,instance,Food_State.InBackpack);
            Selected=index;
            Refresh();
            player.Notify(food.itemName+" added to backpack.");
        }
        finally { transferring=false; }
    }
    public void Drop()
    {
        if(!isActiveAndEnabled || Busy || !player.CanAct || !Item || !Item.drop) return;
        var food=Item;
        int index=Selected;
        transferring=true;
        try
        {
            if(!motor.Grounded || !Item_Drop_Handler.TryPosition(rat,food,out var position) ||
                !world.Place(Inventory.InstanceAt(index),position,null,out var spawned))
            {
                player.Notify("No room to drop here");
                return;
            }
            if(!Inventory.TryRemoveAt(index,food))
            {
                world.Release(spawned,spawned.Instance,Food_State.InBackpack);
                return;
            }
            player.Notify(food.itemName+" dropped.");
        }
        finally { transferring=false; }
    }
}
