using System;
using UnityEngine;
using UnityEngine.InputSystem;

public enum Delivery_State { Available,Accepted,Searching,Returning,Delivering,Completed,Cancelled }

public sealed class Delivery
{
    public readonly string Id=Guid.NewGuid().ToString("N");
    public readonly Restaurant_Owner Owner;
    public readonly Restaurant_Data.Order Order;
    public readonly int Quantity=1;
    public readonly string DeliveryPrompt;
    public Delivery_State State {get;internal set;}
    public Paper_Record[] Paper {get;internal set;}
    public Delivery(Restaurant_Owner owner,Restaurant_Data.Order order)
    {
        Owner=owner;Order=order;DeliveryPrompt="Deliver "+order.item.itemName;
    }
    public string Format(string s)=>s.Replace("{food}",Order.item.itemName).Replace("{restaurant}",Owner.restaurant.title);
}

[DefaultExecutionOrder(-5)]
public sealed class Delivery_Manager : MonoBehaviour
{
    public Player_Interaction player;
    public Food_Spawn_Manager world;
    public Coin_Wallet wallet;
    public Delivery_UI ui;
    public Paper_Animation animations;
    public Delivery Active {get;private set;}
    public Delivery Last {get;private set;}
    public Delivery Offer {get;private set;}
    public bool Reading {get;private set;}
    public event Action<Delivery> StateChanged;
    Backpack_Inventory bag;
    Rat_Controller rat;
    Rat_Input input;
    InputAction map,one,two,three,close,left,right;
    int page,line,opened;
    Restaurant_Owner speaker;
    bool savedEnabled,confirmCancel;
    void Start()
    {
        bag=player.Pack.Inventory;
        rat=player.GetComponent<Rat_Controller>();
        input=player.GetComponent<Rat_Input>();
        map=input.Action("View_Map");one=input.Action("Choice1");two=input.Action("Choice2");
        three=input.Action("Choice3");close=input.Action("CloseDocument");
        left=input.Action("PreviousSlot");right=input.Action("NextSlot");
        ui.Initialize();
        ui.Coins(wallet.Balance);
        bag.Changed+=Reconcile;
        wallet.Changed+=ui.Coins;
    }
    void OnDestroy()
    {
        if(bag!=null)bag.Changed-=Reconcile;
        if(wallet && ui)wallet.Changed-=ui.Coins;
    }
    void OnDisable(){ if(player && player.Modal)Close(); }
    void Update()
    {
        if(Time.timeScale<=0 || !input.isActiveAndEnabled || opened==Time.frameCount)return;
        if(player.Modal)
        {
            if(close.WasPressedThisFrame() || Reading && map.WasPressedThisFrame()){ Close();return; }
            if(Reading)
            {
                if(confirmCancel){if(one.WasPressedThisFrame())Cancel();return;}
                if(two.WasPressedThisFrame()){confirmCancel=true;ui.ConfirmCancel();return;}
                if(left.WasPressedThisFrame() || right.WasPressedThisFrame())ui.Draw(Active,page=1-page);
                return;
            }
            if(one.WasPressedThisFrame())Choose(1);
            else if(two.WasPressedThisFrame())Choose(2);
            else if(three.WasPressedThisFrame())Choose(3);
            return;
        }
        if(map.WasPressedThisFrame() && Active!=null && player.CanAct && !player.Pack.Busy)
        {
            Open();Reading=true;animations.Play(1);ui.Draw(Active,page=0);
        }
    }
    void Open()
    {
        if(player.Pack.Open)player.Pack.Toggle();
        opened=Time.frameCount;
        player.Modal=true;
        savedEnabled=rat.enabled;
        rat.enabled=false;
        player.ClearNotice();
    }
    void Close()
    {
        if(Reading && animations && animations.isActiveAndEnabled) { animations.FoldPaper();animations.HidePaper(); }
        Reading=false;confirmCancel=false;speaker=null;Offer=null;
        if(ui)ui.Close();
        player.Modal=false;
        if(rat)rat.enabled=savedEnabled;
    }
    public bool CanDeliver(Restaurant_Owner owner) => Active!=null && Active.Owner==owner &&
        Active.State==Delivery_State.Returning && bag.Has(Active.Order.item.Id,Active.Quantity);
    void Change(Delivery d,Delivery_State state)
    {
        d.State=state;
        StateChanged?.Invoke(d);
    }
    void Reconcile()
    {
        if(Active==null || Active.State==Delivery_State.Delivering)return;
        var state=bag.Has(Active.Order.item.Id,Active.Quantity) ? Delivery_State.Returning : Delivery_State.Searching;
        if(Active.State!=state)Change(Active,state);
        ui.Objective(Active);
    }
    public void Talk(Restaurant_Owner owner)
    {
        if(player.Modal || !owner || !owner.restaurant || player.Pack.Busy)return;
        if(CanDeliver(owner)){ Deliver(owner);return; }
        Open();speaker=owner;line=0;
        var data=owner.restaurant;
        if(Active!=null)
        {
            bool same=Active.Owner==owner;
            string message=!same ? data.busy : bag.Count>0 ? data.wrong : data.searching;
            ui.Dialogue(data,Active.Format(message).Replace("{held}",player.Pack.Item ? player.Pack.Item.itemName : "another ingredient"),
                same ? "[1] Cancel delivery       [3] Leave" : "[3] Leave");
            return;
        }
        var orders=data.orders;
        int start=UnityEngine.Random.Range(0,orders.Length);
        for(int i=0;i<orders.Length;i++)
        {
            var order=orders[(start+i)%orders.Length];
            if(order.reward<=0 || !world.CanOffer(order.item))continue;
            if(Last!=null && Last.Order.item==order.item && orders.Length>1) { Offer=new Delivery(owner,order);continue; }
            Offer=new Delivery(owner,order);break;
        }
        if(Offer==null) { ui.Dialogue(data,"No requests today.","[3] Leave");return; }
        ShowOffer();
    }
    void ShowOffer()
    {
        var d=speaker.restaurant;
        bool more=line+1<d.introduction.Length;
        string choices=more ? "[1] Continue     [3] Leave" :
            "[1] "+d.offerChoices[0]+"     [2] "+d.offerChoices[1]+"     [3] "+d.offerChoices[2];
        ui.Dialogue(d,Offer.Format(d.introduction[line]),choices,Offer.Order.reward);
    }
    public void Choose(int choice)
    {
        if(!speaker || Reading || !player.Modal)return;
        if(choice==3){Close();return;}
        if(Active!=null)
        {
            if(choice==1 && Active.Owner==speaker) { Close();Cancel(); }
            return;
        }
        if(Offer==null)return;
        if(choice==2){speaker.onDeclined.Invoke();Close();return;}
        if(choice!=1)return;
        if(++line<speaker.restaurant.introduction.Length) { ShowOffer();return; }
        var mission=Offer;
        Close();
        if(!world.Prepare(mission.Order.item,mission.Id))
        {
            player.Notify("Request unavailable. Please try again.");return;
        }
        Active=mission;
        Active.Paper=mission.Owner.restaurant.archive.Issue(mission.Order.item);
        Change(Active,Delivery_State.Accepted);
        Reconcile();
        animations.Play(0);
        mission.Owner.onAccepted.Invoke();
        player.Notify("Delivery accepted. Rider map received.  [M]");
    }
    public bool Deliver(Restaurant_Owner owner)
    {
        if(!owner || !CanDeliver(owner) || !wallet.CanCredit(Active.Order.reward) || player.Pack.Busy)return false;
        var completed=Active;
        Change(completed,Delivery_State.Delivering);
        if(!bag.TryRemove(completed.Order.item.Id,completed.Quantity))
        {
            Change(completed,Delivery_State.Searching);Reconcile();return false;
        }
        wallet.Add(completed.Order.reward);
        animations.Play(6);
        Finish(Delivery_State.Completed);
        ui.Completed(completed,wallet.Balance);
        owner.onCompleted.Invoke();
        return true;
    }
    public void Cancel()
    {
        if(Active==null || Active.State==Delivery_State.Delivering)return;
        if(player.Modal)Close();
        Finish(Delivery_State.Cancelled);
        player.Notify("Delivery cancelled. Contents kept.");
    }
    void Finish(Delivery_State state)
    {
        Last=Active;Active=null;Last.Paper=null;
        animations.HidePaper();
        Change(Last,state);
        ui.Objective(null);
    }
}



