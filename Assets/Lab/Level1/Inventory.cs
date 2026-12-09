using System;
using System.Collections.Generic;

// УРОВЕНЬ 1. «Инвентарь героя» — работа со списком List<Item>.
// Замените каждую строку  throw new NotImplementedException();  своим кодом.
// Проверка: меню «Лаборатория → Открыть лабораторку» → «Проверить уровень 1».
public class Inventory
{
    private List<Item> items = new List<Item>();

    public float MaxWeight { get; private set; }   // сколько герой может унести
    public int Count => items.Count;                // сколько предметов в инвентаре
    public IReadOnlyList<Item> Items => items;      // для чтения снаружи

    public Inventory(float maxWeight)
    {
        MaxWeight = maxWeight;
    }

    // Задача 1.1. Общий вес всех предметов.
    // Подсказка: пройдите циклом foreach по items и сложите Weight.
    public float GetTotalWeight()
    {
        throw new NotImplementedException();
    }

    // Задача 1.2. Добавить предмет, если он «влезает» по весу.
    // Если общий вес + вес предмета больше MaxWeight — не добавлять и вернуть false.
    // Иначе добавить в список и вернуть true.
    public bool AddItem(Item item)
    {
        throw new NotImplementedException();
    }

    // Задача 1.3. Удалить ПЕРВЫЙ предмет с таким именем (без учёта регистра: "меч" == "Меч").
    // Вернуть true, если удалили, и false, если такого нет.
    // Подсказка: string.Equals(a, b, StringComparison.OrdinalIgnoreCase)
    public bool RemoveItem(string name)
    {
        throw new NotImplementedException();
    }

    // Задача 1.4. Сколько предметов указанного типа.
    public int CountByType(string type)
    {
        throw new NotImplementedException();
    }

    // Задача 1.5. Самый дорогой предмет. Если инвентарь пуст — вернуть null.
    public Item GetMostExpensive()
    {
        throw new NotImplementedException();
    }

    // Задача 1.6. Новый список предметов, которые стоят МЕНЬШЕ указанной цены.
    // Исходный список items не меняйте.
    public List<Item> GetItemsCheaperThan(int price)
    {
        throw new NotImplementedException();
    }

    // БОНУС 1.7. Продать все предметы указанного типа:
    // удалить их из инвентаря и вернуть сумму их цен.
    // Осторожно: нельзя удалять из списка внутри foreach по этому же списку!
    public int SellAll(string type)
    {
        throw new NotImplementedException();
    }
}
