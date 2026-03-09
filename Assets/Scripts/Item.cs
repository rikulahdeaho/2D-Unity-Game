using UnityEngine;

[CreateAssetMenu(fileName = "New Item", menuName = "Items")]
public class Item : ScriptableObject
{
    public int heal;
    public int ammo;
    public enum ItemTypes { Consumable, Special, Ammo, Rocket, Heal }
    public ItemTypes itemType;
}
