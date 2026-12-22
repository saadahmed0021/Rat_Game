using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public sealed class Interaction_UI : MonoBehaviour
{
    [SerializeField] CanvasGroup group;
    [SerializeField] Text caption;

    [SerializeField] float fade = 9;
    string message, last, item;
    float until;
    InputAction a,b;
    public void ClearNotice() => until=0;
    public void Notify(string value) { message=value; until=Time.unscaledTime+2; }
    public void Hide() { group.alpha=0; until=0; }
    void OnEnable() => InputSystem.onActionChange += Changed;
    void OnDisable() => InputSystem.onActionChange -= Changed;
    void Changed(object obj,InputActionChange change)
    {
        if(change==InputActionChange.BoundControlsChanged) { a=null; b=null; last=null; }
    }
    static string Binding(InputAction action) => action==null ? "" : "["+action.GetBindingDisplayString(0)+"] ";
    public void Show(InputAction use,string text,InputAction drop,string label)
    {
        if(Time.unscaledTime<until && Time.timeScale>0) { text=message; use=null; }
        string nameOfItem = drop!=null ? label : null;
        bool visible = !string.IsNullOrEmpty(text) || nameOfItem!=null;
        if(visible && (a!=use || b!=drop || last!=text || item!=nameOfItem))
        {
            a=use; b=drop; last=text; item=nameOfItem;
            caption.text=Binding(use)+text+(drop==null ? "" : (string.IsNullOrEmpty(text) ? "" : "   •   ")+Binding(drop)+"Drop "+item);
        }
        group.alpha=Mathf.MoveTowards(group.alpha,visible ? 1 : 0,fade*Time.unscaledDeltaTime);
    }
}

