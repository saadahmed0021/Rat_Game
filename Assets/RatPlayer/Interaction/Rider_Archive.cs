using UnityEngine;
using System.Linq;

public enum Risk { Safe, Moderate, Dangerous, Extreme, Unknown }

[CreateAssetMenu(menuName="Rat/Rider archive")]
public sealed class Rider_Archive : ScriptableObject
{
    [System.Serializable] public class Report
    {
        public string roomId,rider,note;
        public Food_Item_Data food;
        public Food_Category category;
        [Range(0,100)] public int estimate;
        public int days;
    }
    [System.Serializable] public class Sketch
    {
        public string id,title,warning,passage;
        public Vector2 center;
        public int floor,days;
        public Risk risk;
        [Range(-1,100)] public int encounter=-1;
    }
    public Sketch[] rooms;
    public Report[] reports;
    public Paper_Record[] Issue(Food_Item_Data item)
    {
        return rooms.Select(room=>
        {
            var match=reports.FirstOrDefault(r=>r.roomId==room.id && r.food==item)
                ?? reports.FirstOrDefault(r=>r.roomId==room.id && !r.food && r.category==item.category);
            return new Paper_Record(room,match);
        }).ToArray();
    }
}

public sealed class Paper_Record
{
    public readonly Rider_Archive.Sketch room;
    public readonly Rider_Archive.Report report;
    public Paper_Record(Rider_Archive.Sketch room,Rider_Archive.Report report)
    { this.room=room;this.report=report; }
}
