using UnityEngine;

public sealed class Food_Spawn_Point : MonoBehaviour
{
    public string id;
    public House_Room room;
    public Food_Category[] categories;
    public Food_Item_Data[] allowed;
    [Range(0,1)] public float probability=.13f;
    public bool available=true;
    public Vector3 maxSize=new(.16f,.16f,.16f);
    public Carryable_Object Active {get;internal set;}
    public bool Eligible(Food_Item_Data item)
    {
        if(!available || !isActiveAndEnabled || !room || !item || !item.pickup ||
            item.size.x>maxSize.x || item.size.y>maxSize.y || item.size.z>maxSize.z) return false;
        if(allowed!=null && allowed.Length>0 && System.Array.IndexOf(allowed,item)<0) return false;
        return categories==null || categories.Length==0 || System.Array.IndexOf(categories,item.category)>=0;
    }
    public Vector3 Spot(Food_Item_Data item) => transform.position+Vector3.up*(item.size.y*.5f+.003f);
    public bool Fits(Food_Item_Data item) => !Active && Eligible(item) &&
        Physics.Raycast(transform.position+Vector3.up*.02f,Vector3.down,out var hit,.025f,Physics.DefaultRaycastLayers,QueryTriggerInteraction.Ignore)
        && hit.normal.y>.985f && !hit.rigidbody &&
        !Physics.CheckBox(Spot(item),item.size*.5f,transform.rotation,~0,QueryTriggerInteraction.Ignore);
    void OnDrawGizmos()
    {
        Gizmos.color=Active ? Color.yellow : Color.cyan;
        Gizmos.DrawWireCube(transform.position+Vector3.up*maxSize.y*.5f,maxSize);
    }
}
