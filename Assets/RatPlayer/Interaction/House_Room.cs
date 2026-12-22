using UnityEngine;

public enum Room_Kind { Kitchen,Dining,Store,Living,Bedroom,Bath,Garage,Hall,Landing }
public sealed class House_Room : MonoBehaviour
{
    public string id,title;
    public Room_Kind kind;
    public Bounds bounds;
    public int floor;
    public bool Explored {get;private set;}
    public Food_Spawn_Point[] points;
    public void Visit(Vector3 position) { if(!Explored && bounds.Contains(position)) Explored=true; }
    void OnDrawGizmosSelected()
    {
        Gizmos.color=new Color(.4f,.8f,1,.4f);
        Gizmos.DrawWireCube(bounds.center,bounds.size);
    }
}
