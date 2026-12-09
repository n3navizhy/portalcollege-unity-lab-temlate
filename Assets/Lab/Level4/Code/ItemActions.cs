using System;
using System.Collections.Generic;

// ЗАДАНИЕ 4.1. Действия со списком предметов — здесь работает полиморфизм:
// в списке List<Item> лежат разные предметы, и у каждого вызывается СВОЙ Use.
public static class ItemActions
{
    // 4.1.4. Использовать все предметы по очереди и вернуть список сообщений.
    // Подсказка: foreach (Item item in items) messages.Add(item.Use(hero));
    public static List<string> UseAll(Hero hero, List<Item> items)
    {
        throw new NotImplementedException();
    }

    // 4.1.5. Суммарный урон всего оружия в списке. Не-оружие пропускаем.
    // Подсказка: if (item is Weapon w) { ... w.Damage ... }
    public static int TotalDamage(List<Item> items)
    {
        throw new NotImplementedException();
    }

    // 4.1.6 БОНУС. Оружие с максимальным уроном. Если оружия нет — null.
    public static Weapon BestWeapon(List<Item> items)
    {
        throw new NotImplementedException();
    }
}
