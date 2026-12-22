using UnityEngine;

public sealed class Coin_Wallet : MonoBehaviour
{
    public int Balance {get;private set;}
    public event System.Action<int> Changed;
    public bool CanCredit(int amount)=>amount>0 && Balance<=int.MaxValue-amount;
    public bool Add(int amount)
    {
        if(!CanCredit(amount)) return false;
        Balance+=amount;
        Changed?.Invoke(Balance);
        return true;
    }
    public bool Spend(int amount)
    {
        if(amount<=0 || amount>Balance) return false;
        Balance-=amount;
        Changed?.Invoke(Balance);
        return true;
    }
}
