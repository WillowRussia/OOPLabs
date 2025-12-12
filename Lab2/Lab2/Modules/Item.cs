namespace RPGInventorySystem.Modules
{
    public enum ItemRarity
    {
        Common, Uncommon, Rare, Epic, Legendary
    }

    public interface IItem
    {
        string Name { get; }
        string Description { get; }
        ItemRarity Rarity { get; }
    }

}