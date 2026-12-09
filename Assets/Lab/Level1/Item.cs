// УРОВЕНЬ 1. Предмет инвентаря. Этот класс уже готов — менять не нужно.
// На уровне 4 от него наследуются Weapon, Armor и Potion.
public class Item
{
    public string Name { get; private set; }
    public string Type { get; private set; }   // "оружие", "броня", "зелье"...
    public float Weight { get; private set; }  // вес в кг
    public int Price { get; private set; }     // цена в монетах

    public Item(string name, string type, float weight, int price)
    {
        Name = name;
        Type = type;
        Weight = weight;
        Price = price;
    }

    // Уровень 4: что происходит, когда герой использует предмет.
    // virtual — наследники могут заменить это поведение своим (override).
    public virtual string Use(Hero hero)
    {
        return $"{Name}: этот предмет нельзя использовать";
    }

    public override string ToString() => $"{Name} ({Type}, {Weight} кг, {Price} монет)";
}
