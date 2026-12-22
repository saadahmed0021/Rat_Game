using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;

public sealed class Backpack_UI : MonoBehaviour
{
    [SerializeField] Font font;
    [SerializeField] Color ink=new Color(.048f,.078f,.095f,.95f);
    [SerializeField] Color gold=new Color(1,.8f,.39f);
    readonly List<Image> cells=new();
    readonly List<Image> icons=new();
    RectTransform panel,grid;
    Text count,selected,hint;
    Image badge;
    public bool Open => panel && panel.gameObject.activeSelf;
    RectTransform Rect(string label,Transform parent,float x,float y,float width,float height)
    {
        var t=(RectTransform)new GameObject(label,typeof(RectTransform)).transform;
        t.SetParent(parent,false);
        t.pivot=t.anchorMin=t.anchorMax=new Vector2(1,1);
        t.anchoredPosition=new Vector2(-x,-y);
        t.sizeDelta=new Vector2(width,height);
        return t;
    }
    Image Paint(RectTransform t,Color c)
    {
        var image=t.gameObject.AddComponent<Image>();
        image.color=c;
        image.raycastTarget=false;
        return image;
    }
    Text Caption(string name,Transform parent,float x,float y,float width,int size)
    {
        var t=Rect(name,parent,x,y,width,34).gameObject.AddComponent<Text>();
        t.font=font;
        t.fontSize=size;
        t.alignment=TextAnchor.MiddleCenter;
        t.resizeTextForBestFit=true;
        t.resizeTextMinSize=12;
        t.resizeTextMaxSize=size;
        t.raycastTarget=false;
        return t;
    }
    public void Initialize()
    {
        if(panel) return;
        var bar=Rect("Backpack status",transform,32,30,282,60);
        Paint(bar,ink);
        badge=Paint(Rect("Pack",bar,225,8,44,44),Color.white);
        count=Caption("Capacity",bar,66,13,157,22);
        Caption("Shortcut",bar,9,13,54,17).text="[Tab]";
        panel=Rect("Backpack contents",transform,32,96,282,180);
        Paint(panel,ink);
        grid=Rect("Slots",panel,0,0,282,76);
        selected=Caption("Selected food",panel,9,89,264,22);
        selected.color=gold;
        hint=Caption("Controls",panel,8,128,266,16);
        SetOpen(false);
    }
    public void SetOpen(bool value)
    {
        if(panel) panel.gameObject.SetActive(value);
    }
    public void Render(Backpack_Inventory bag,int index)
    {
        badge.sprite=bag.Equipped.Icon;
        count.text="Backpack: "+bag.Count+"/"+bag.Capacity;
        int cols=Mathf.Min(5,bag.Capacity);
        int rows=(bag.Capacity+cols-1)/cols;
        float width=Mathf.Max(282,cols*74+24);
        panel.sizeDelta=new Vector2(width,rows*74+104);
        grid.sizeDelta=new Vector2(width,rows*74);
        while(cells.Count<bag.Capacity)
        {
            var slot=Rect("Slot "+(cells.Count+1),grid,0,0,66,66);
            cells.Add(Paint(slot,ink));
            Paint(Rect("Well",slot,3,3,60,60),new Color(.13f,.19f,.21f));
            icons.Add(Paint(Rect("Food",slot,5,5,56,56),Color.white));
        }
        for(int i=0;i<cells.Count;i++)
        {
            bool active=i<bag.Capacity;
            cells[i].gameObject.SetActive(active);
            if(!active) continue;
            cells[i].rectTransform.anchoredPosition=new Vector2(-(width-cols*74)/2-4-74*(cols-1-i%cols),-14-i/cols*74);
            cells[i].color=i==index ? gold : new Color(.27f,.34f,.37f);
            icons[i].sprite=bag[i] ? bag[i].icon : null;
            icons[i].enabled=icons[i].sprite;
        }
        selected.rectTransform.anchoredPosition=new Vector2(-(width-264)/2,-rows*74-14);
        hint.rectTransform.anchoredPosition=new Vector2(-(width-266)/2,-rows*74-49);
        selected.text=bag[index] ? bag[index].itemName : "Empty slot";
        hint.text=(bag.Capacity>1 ? "Left / Right to select     " : "")+(bag[index] ? "[G] Drop" : "[Tab] Close");
    }
}
