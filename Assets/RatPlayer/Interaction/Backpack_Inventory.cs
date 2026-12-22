using System;
using UnityEngine;

public sealed class Backpack_Inventory
{
    Food_Instance[] slots;
    bool notifying;
    public Backpack_Data Equipped {get;private set;}
    public int Capacity => slots.Length;
    public int Count {get;private set;}
    public bool Full => Count>=Capacity;
    public event Action Changed;
    public event Action<int> CapacityChanged;
    public Food_Item_Data this[int index] => InstanceAt(index)?.Data;
    public Food_Instance InstanceAt(int index) => (uint)index<slots.Length ? slots[index] : null;

    public Backpack_Inventory(Backpack_Data initial)
    {
        if(!initial || initial.Capacity<1) throw new ArgumentException("Missing or invalid backpack");
        Equipped=initial;
        slots=new Food_Instance[initial.Capacity];
    }
    void Publish(bool resized=false)
    {
        notifying=true;
        try
        {
            if(resized) CapacityChanged?.Invoke(Capacity);
            Changed?.Invoke();
        }
        catch(Exception ex) { Debug.LogException(ex); }
        finally { notifying=false; }
    }
    public bool TryEquip(Backpack_Data next)
    {
        if(notifying || !next || next.Capacity<1 || next.Capacity<Count) return false;
        bool resize=next.Capacity!=Capacity;
        if(resize)
        {
            var updated=new Food_Instance[next.Capacity];
            int n=0;
            foreach(var item in slots) if(item!=null) updated[n++]=item;
            slots=updated;
        }
        Equipped=next;
        Publish(resize);
        return true;
    }
    public bool TryAdd(Food_Item_Data item,out int slot) => TryStore(new Food_Instance(item),out slot);
    internal bool TryStore(Food_Instance instance,out int slot)
    {
        slot=-1;
        var item=instance?.Data;
        if(instance==null || Array.IndexOf(slots,instance)>=0 || notifying || Full || !item || string.IsNullOrWhiteSpace(item.Id)) return false;
        slot=Array.IndexOf(slots,null);
        if(slot<0) return false;
        slots[slot]=instance;
        instance.State=Food_State.InBackpack;
        Count++;
        Publish();
        return true;
    }
    public bool TryRemoveAt(int index,Food_Item_Data expected)
    {
        if(notifying || !expected || this[index]!=expected) return false;
        if(slots[index].State==Food_State.InBackpack) slots[index].State=Food_State.Recycled;
        slots[index]=null;
        Count--;
        Publish();
        return true;
    }
    public int Quantity(string id)
    {
        int n=0;
        foreach(var item in slots) if(item!=null && item.State==Food_State.InBackpack && item.FoodId==id) n++;
        return n;
    }
    public bool Has(string id,int amount=1) => amount>0 && !string.IsNullOrEmpty(id) && Quantity(id)>=amount;
    public bool TryRemove(string id,int amount=1)
    {
        if(notifying || !Has(id,amount)) return false;
        for(int i=0;i<Capacity && amount>0;i++)
        {
            if(slots[i]==null || slots[i].State!=Food_State.InBackpack || slots[i].FoodId!=id) continue;
            slots[i].State=Food_State.Delivered;
            slots[i]=null;
            Count--;
            amount--;
        }
        Publish();
        return true;
    }
}
