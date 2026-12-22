using UnityEngine;
using UnityEngine.UI;
using System.Text;

public sealed class Delivery_UI : MonoBehaviour
{
    public Font body;
    public Sprite[] sheets;
    Font script;
    RectTransform root,objective,dialogue,paper,receipt,shade;
    Text balance,task,person,speech,options,notice,title,notes,caption,keys;
    Text[] labels;
    readonly Color ink=new(.17f,.115f,.062f),gold=new(1,.8f,.39f),dark=new(.04f,.076f,.09f,.96f);
    float hide;
    RectTransform Panel(string id,Transform parent,float x,float y,float w,float h,Color color)
    {
        var rect=(RectTransform)new GameObject(id,typeof(RectTransform)).transform;
        rect.SetParent(parent,false);
        rect.sizeDelta=new Vector2(w,h);
        rect.anchoredPosition=new Vector2(x,y);
        if(color.a>0)
        {
            var bg=rect.gameObject.AddComponent<Image>();bg.color=color;bg.raycastTarget=false;
        }
        return rect;
    }
    Text Word(string id,Transform parent,float x,float y,float w,float h,int size,Color color,bool pen=false)
    {
        var t=Panel(id,parent,x,y,w,h,Color.clear).gameObject.AddComponent<Text>();
        t.font=pen ? script : body;t.color=color;t.fontSize=size;
        t.alignment=TextAnchor.MiddleLeft;t.resizeTextForBestFit=true;t.resizeTextMinSize=12;t.resizeTextMaxSize=size;
        t.raycastTarget=false;return t;
    }
    public void Initialize()
    {
        script=Font.CreateDynamicFontFromOSFont(new[]{"Segoe Print","Segoe Script","Comic Sans MS","Arial"},24);
        if(!script)script=body;
        root=Panel("Deliveries",transform,0,0,1600,900,Color.clear);
        var bar=Panel("Wallet",root,-668,390,196,54,dark);
        balance=Word("Coins",bar,0,0,158,44,23,gold);
        objective=Panel("Current delivery",root,-560,275,412,150,dark);
        task=Word("Order",objective,0,0,370,136,21,Color.white);
        objective.gameObject.SetActive(false);
        receipt=Panel("Delivery receipt",root,-518,276,496,152,dark);
        notice=Word("Earned",receipt,0,0,455,135,22,gold);
        receipt.gameObject.SetActive(false);
        dialogue=Panel("Conversation",root,0,-226,944,274,dark);
        person=Word("Speaker",dialogue,0,91,876,44,26,gold);
        speech=Word("Conversation text",dialogue,0,7,876,106,26,Color.white);
        options=Word("Choices",dialogue,0,-90,876,44,23,gold);
        shade=Panel("Paper shade",root,0,0,4800,3000,new Color(.045f,.027f,.015f,.83f));
        paper=Panel("Rider notebook",root,0,0,1480,804,Color.white);
        title=Word("Assignment",paper,0,343,1370,60,35,ink,true);
        caption=Word("Floor",paper,-225,-345,930,47,21,ink,true);
        notes=Word("Journal",paper,477,3,430,602,22,ink,true);
        keys=Word("Page keys",paper,487,-345,417,60,18,ink);
        var rumor=Word("Old claim",paper,-457,-278,400,37,16,ink,true);
        rumor.text="Always stocked";
        var strike=Panel("Correction",rumor.transform,-118,0,150,2,new Color(.57f,.17f,.08f));
        strike.localRotation=Quaternion.Euler(0,0,4);
        labels=new Text[14];
        for(int i=0;i<labels.Length;i++)
        {
            labels[i]=Word("Ink "+i,paper,0,0,165,90,18,ink,true);
            labels[i].alignment=TextAnchor.MiddleCenter;
        }
        Close();
    }
    void LateUpdate()
    {
        if(!root)return;
        var size=((RectTransform)transform).rect.size;
        root.localScale=Vector3.one*Mathf.Min(size.x/1600,size.y/900);
        if(receipt.gameObject.activeSelf && Time.unscaledTime>=hide)receipt.gameObject.SetActive(false);
    }
    public void Coins(int value)=>balance.text="COINS     "+value;
    public void Objective(Delivery d)
    {
        objective.gameObject.SetActive(d!=null);
        if(d==null)return;
        receipt.gameObject.SetActive(false);
        task.text="<color=#FFD477>DELIVERY    /    "+d.Owner.restaurant.title+"</color>\n"+d.Order.item.itemName+
            "   × "+d.Quantity+"      +"+d.Order.reward+" coins\n"+
            (d.State==Delivery_State.Returning ? "Return to the restaurant." : d.Format(d.Order.description))+"\n[M] Rider map";
    }
    public void Completed(Delivery d,int coins)
    {
        receipt.gameObject.SetActive(true);hide=Time.unscaledTime+5;
        notice.text="Delivery completed    /    "+d.Owner.restaurant.title+"\n"+d.Order.item.itemName+
            "   +"+d.Order.reward+" coins     Balance "+coins+"\n"+d.Owner.restaurant.thanks;
    }
    public void Dialogue(Restaurant_Data d,string text,string choices,int reward=0)
    {
        dialogue.gameObject.SetActive(true);
        person.text=d.owner+"    /    "+d.title+(reward>0 ? "      +"+reward+" coins" : "");
        speech.text=text;options.text=choices;
    }
    public void Close()
    {
        if(shade)shade.gameObject.SetActive(false);
        if(paper)paper.gameObject.SetActive(false);
        if(dialogue)dialogue.gameObject.SetActive(false);
    }
    public void ConfirmCancel() => keys.text="Cancel delivery?    [1] Yes     [M] Keep it";
    public void Draw(Delivery d,int floor)
    {
        keys.text="[Left / Right] Floor    [M] Close    [2] Cancel order";
        shade.gameObject.SetActive(true);paper.gameObject.SetActive(true);
        paper.GetComponent<Image>().sprite=sheets[floor];
        title.text="Juniper    /    "+d.Owner.restaurant.title+"     •     "+d.Order.item.itemName+"     /     "+(floor==0?"Ground floor":"Upper floor");
        caption.text="Rider estimates only. Old sightings and warnings can be wrong.";
        var lines=new StringBuilder("Field notes     /     older rides\n\n");
        if(d.Paper.Length>labels.Length)
        {
            int old=labels.Length;
            System.Array.Resize(ref labels,d.Paper.Length);
            for(int j=old;j<labels.Length;j++)labels[j]=Word("Ink "+j,paper,0,0,144,82,18,ink,true);
        }
        foreach(var old in labels)old.text="";
        int i=0;
        foreach(var row in d.Paper)
        {
            var room=row.room;
            if(room.floor!=floor)continue;
            var label=labels[i++];
            var report=row.report;
            label.rectTransform.anchoredPosition=room.center;
            float width=144;
            label.rectTransform.sizeDelta=new Vector2(width,82);
            var risk=room.risk switch {Risk.Extreme=>"!! Extreme",Risk.Dangerous=>"! Dangerous",Risk.Moderate=>"Moderate",_=>room.risk.ToString()};
            label.text=room.title+"\n"+(report==null ? "?" : report.estimate+"%")+"   "+risk;
            label.color=room.risk==Risk.Dangerous || room.risk==Risk.Extreme ? new Color(.53f,.095f,.045f) : ink;
            if(report!=null)
                lines.Append(room.title+" / "+report.rider+", "+report.days+"d\n"+report.note+"\n");
            if(!string.IsNullOrEmpty(room.warning))lines.Append(room.warning+" ("+room.days+"d)\n");
            if(!string.IsNullOrEmpty(room.passage))lines.Append(room.passage+"\n");
            if(report!=null || !string.IsNullOrEmpty(room.warning))lines.AppendLine();
        }
        for(;i<labels.Length;i++)labels[i].text="";
        notes.text=lines.Append("   — Juniper riders").ToString();
    }
}



