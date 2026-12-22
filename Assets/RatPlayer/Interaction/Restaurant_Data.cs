using UnityEngine;

[CreateAssetMenu(menuName="Rat/Restaurant")]
public sealed class Restaurant_Data : ScriptableObject
{
    [System.Serializable] public class Order
    {
        public Food_Item_Data item;
        [Min(1)] public int reward;
        [TextArea] public string description="Find {food} inside the human house.";
    }
    public string id,title,owner;
    public Order[] orders;
    public Rider_Archive archive;
    [TextArea] public string[] introduction;
    [TextArea] public string wrong="I asked for {food}. That looks like {held}.";
    [TextArea] public string searching="Still looking for {food}? The riders only wrote down their best guesses.";
    [TextArea] public string thanks="Just in time for supper!";
    [TextArea] public string busy="Finish your delivery for {restaurant} first.";
    public string[] offerChoices={"Accept Delivery","Decline","Leave"};
}
