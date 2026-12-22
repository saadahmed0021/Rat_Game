using UnityEngine;

// Shared world prefab settings, including the original non-food parcel.
[CreateAssetMenu(menuName="Rat/World object")]
public class Carry_Data : ScriptableObject
{
    public Vector3 size;
    [Min(.001f)] public float weight=1;
    public bool pickup=true, drop=true;
}
