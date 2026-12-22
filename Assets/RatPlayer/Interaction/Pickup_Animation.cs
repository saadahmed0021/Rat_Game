using UnityEngine;
using System;

// Optional state on the existing Animator. Its clip calls StoreInBackpack at the transfer frame.
[RequireComponent(typeof(Animator))]
public sealed class Pickup_Animation : MonoBehaviour
{
    [SerializeField] string statePath;
    [SerializeField,Min(0)] int layer;
    [SerializeField,Min(.2f)] float timeout=3;
    Animator animator;
    Action<bool> completion;
    int state;
    float deadline;
    bool entered;
    void Awake() => animator=GetComponent<Animator>();
    public bool Begin(Action<bool> callback)
    {
        if(string.IsNullOrWhiteSpace(statePath) || !animator || !animator.isActiveAndEnabled ||
            layer>=animator.layerCount || !animator.HasState(layer,state=Animator.StringToHash(statePath))) return false;
        Cancel();
        entered=false;
        completion=callback;
        deadline=Time.time+timeout;
        animator.Play(state,layer,0);
        return true;
    }
    public void StoreInBackpack()
    {
        if(completion!=null && animator.GetCurrentAnimatorStateInfo(layer).fullPathHash==state &&
            !animator.IsInTransition(layer)) Complete(true);
    }
    void LateUpdate()
    {
        if(completion==null) return;
        if(!animator.isActiveAndEnabled || Time.time>=deadline) { Cancel(); return; }
        var info=animator.GetCurrentAnimatorStateInfo(layer);
        if(info.fullPathHash==state)
        {
            entered=true;
            if(animator.IsInTransition(layer)) Cancel();
            else if(info.normalizedTime>=.98f) Complete(true);
        }
        else if(entered) Cancel();
    }
    void Complete(bool ok)
    {
        var callback=completion;
        completion=null;
        callback?.Invoke(ok);
    }
    public void Cancel() => Complete(false);
    void OnDisable() => Cancel();
}
