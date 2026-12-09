using System;
using System.Collections.Generic;

// Автопроверка уровней 1 и 2. Студентам менять не нужно.
// Файл не зависит от Unity: те же проверки запускаются на GitHub.
public enum CheckStatus { Pass, Fail, NotDone }

public class CheckResult
{
    public string Name;
    public CheckStatus Status;
    public string Message;
    public bool Bonus;
}

public static class LabChecks
{
    // Тест возвращает null, если всё верно, или текст ошибки.
    static CheckResult Run(string name, Func<string> test, bool bonus = false)
    {
        var r = new CheckResult { Name = name, Bonus = bonus };
        try
        {
            string err = test();
            r.Status = err == null ? CheckStatus.Pass : CheckStatus.Fail;
            r.Message = err;
        }
        catch (NotImplementedException)
        {
            r.Status = CheckStatus.NotDone;
            r.Message = "Метод ещё не написан";
        }
        catch (Exception e)
        {
            r.Status = CheckStatus.Fail;
            r.Message = "Программа упала: " + e.GetType().Name + " — " + e.Message;
        }
        return r;
    }

    static bool Same(float a, float b) => Math.Abs(a - b) < 0.001f;

    // ---------------- УРОВЕНЬ 1 ----------------
    static Item Sword() => new Item("Меч", "оружие", 5f, 100);
    static Item Bow() => new Item("Лук", "оружие", 3f, 80);
    static Item Potion() => new Item("Зелье", "зелье", 0.5f, 20);
    static Item Armor() => new Item("Кольчуга", "броня", 10f, 150);

    static Inventory Filled()
    {
        var inv = new Inventory(100f);
        inv.AddItem(Sword()); inv.AddItem(Bow()); inv.AddItem(Potion()); inv.AddItem(Armor());
        inv.AddItem(new Item("Зелье", "зелье", 0.5f, 25));
        return inv;
    }

    public static List<CheckResult> Level1()
    {
        var list = new List<CheckResult>();

        list.Add(Run("1.1 GetTotalWeight: пустой инвентарь весит 0", () =>
        {
            var inv = new Inventory(10f);
            float w = inv.GetTotalWeight();
            return Same(w, 0f) ? null : $"Ожидали 0, получили {w}";
        }));

        list.Add(Run("1.2 AddItem: предмет добавляется", () =>
        {
            var inv = new Inventory(20f);
            if (!inv.AddItem(Sword())) return "AddItem вернул false, хотя место есть";
            if (inv.Count != 1) return $"В инвентаре {inv.Count} предметов, ожидали 1";
            return null;
        }));

        list.Add(Run("1.2 AddItem: нельзя превысить MaxWeight", () =>
        {
            var inv = new Inventory(15f);
            if (!inv.AddItem(Sword())) return "Меч (5 кг) не влез в пустой инвентарь на 15 кг";
            if (!inv.AddItem(Armor())) return "Кольчуга (10 кг) должна влезть: 5 + 10 = 15 — ровно максимум";
            if (inv.AddItem(Potion())) return "Зелье (0.5 кг) не должно влезть: 15.5 > 15";
            if (inv.Count != 2) return $"Должно быть 2 предмета, а их {inv.Count}";
            return null;
        }));

        list.Add(Run("1.1 GetTotalWeight: считает сумму весов", () =>
        {
            float w = Filled().GetTotalWeight();
            return Same(w, 19f) ? null : $"Ожидали 19, получили {w}";
        }));

        list.Add(Run("1.3 RemoveItem: удаляет без учёта регистра", () =>
        {
            var inv = Filled();
            if (!inv.RemoveItem("меч")) return "RemoveItem(\"меч\") вернул false, а «Меч» в инвентаре есть";
            if (inv.Count != 4) return $"После удаления должно остаться 4 предмета, осталось {inv.Count}";
            foreach (var it in inv.Items) if (it.Name == "Меч") return "Меч всё ещё в инвентаре";
            return null;
        }));

        list.Add(Run("1.3 RemoveItem: удаляет только первый и возвращает false, если нет", () =>
        {
            var inv = Filled();
            inv.RemoveItem("Зелье");
            int potions = 0;
            foreach (var it in inv.Items) if (it.Name == "Зелье") potions++;
            if (potions != 1) return $"Было 2 зелья, после одного удаления должно остаться 1, осталось {potions}";
            if (inv.RemoveItem("Дракон")) return "RemoveItem(\"Дракон\") должен вернуть false";
            return null;
        }));

        list.Add(Run("1.4 CountByType", () =>
        {
            var inv = Filled();
            int a = inv.CountByType("оружие"), b = inv.CountByType("зелье"), c = inv.CountByType("щит");
            if (a != 2) return $"Оружия должно быть 2, получили {a}";
            if (b != 2) return $"Зелий должно быть 2, получили {b}";
            if (c != 0) return $"Щитов должно быть 0, получили {c}";
            return null;
        }));

        list.Add(Run("1.5 GetMostExpensive", () =>
        {
            if (new Inventory(10f).GetMostExpensive() != null) return "Для пустого инвентаря нужно вернуть null";
            var best = Filled().GetMostExpensive();
            if (best == null) return "Вернули null для непустого инвентаря";
            return best.Name == "Кольчуга" ? null : $"Самая дорогая — Кольчуга (150), а получили {best.Name}";
        }));

        list.Add(Run("1.6 GetItemsCheaperThan", () =>
        {
            var inv = Filled();
            var cheap = inv.GetItemsCheaperThan(80);
            if (cheap == null) return "Вернули null вместо списка";
            if (cheap.Count != 2) return $"Дешевле 80 — два зелья, а в списке {cheap.Count} шт. (Лук стоит ровно 80 и не подходит)";
            if (inv.Count != 5) return "Исходный инвентарь изменился — так нельзя";
            return null;
        }));

        list.Add(Run("1.7 БОНУС SellAll", () =>
        {
            var inv = Filled();
            int money = inv.SellAll("зелье");
            if (money != 45) return $"Два зелья стоят 20 + 25 = 45, получили {money}";
            if (inv.CountByType("зелье") != 0) return "Зелья остались в инвентаре";
            if (inv.Count != 3) return $"Должно остаться 3 предмета, осталось {inv.Count}";
            return null;
        }, bonus: true));

        return list;
    }

    // ---------------- УРОВЕНЬ 2 ----------------
    public static List<CheckResult> Level2()
    {
        var list = new List<CheckResult>();

        list.Add(Run("2.1–2.2 AddResource и GetAmount", () =>
        {
            var c = new CraftingSystem();
            if (c.GetAmount("Золото") != 0) return "GetAmount для несуществующего ресурса должен вернуть 0";
            c.AddResource("Железо", 3);
            c.AddResource("Железо", 2);
            int a = c.GetAmount("Железо");
            if (a != 5) return $"3 + 2 Железа = 5, а получили {a}";
            c.AddResource("Дерево", 0);
            c.AddResource("Дерево", -4);
            if (c.Resources.ContainsKey("Дерево")) return "AddResource с amount <= 0 не должен создавать запись";
            return null;
        }));

        list.Add(Run("2.3 CanCraft", () =>
        {
            var c = new CraftingSystem();
            c.AddResource("Железо", 3); c.AddResource("Дерево", 1);
            if (!c.CanCraft("Меч")) return "На Меч (3 Железа + 1 Дерево) ресурсов хватает, а CanCraft вернул false";
            if (c.CanCraft("Лук")) return "На Лук не хватает Дерева и Нити, а CanCraft вернул true";
            if (c.CanCraft("Танк")) return "Рецепта «Танк» нет — нужно вернуть false";
            return null;
        }));

        list.Add(Run("2.4 Craft: успешный крафт", () =>
        {
            var c = new CraftingSystem();
            c.AddResource("Железо", 3); c.AddResource("Дерево", 2);
            if (!c.Craft("Меч")) return "Craft(\"Меч\") вернул false, хотя ресурсов хватает";
            if (c.GetAmount("Меч") != 1) return "Готовый Меч не появился на складе";
            if (c.Resources.ContainsKey("Железо")) return "Железо кончилось (0) — ключ нужно удалить из словаря";
            if (c.GetAmount("Дерево") != 1) return $"Дерева должно остаться 1, осталось {c.GetAmount("Дерево")}";
            return null;
        }));

        list.Add(Run("2.4 Craft: без ресурсов ничего не списывается", () =>
        {
            var c = new CraftingSystem();
            c.AddResource("Дерево", 5); c.AddResource("Нить", 1);
            if (c.Craft("Лук")) return "Нити не хватает, Craft должен вернуть false";
            if (c.GetAmount("Дерево") != 5) return "Дерево списалось, хотя крафт не удался";
            if (c.GetAmount("Лук") != 0) return "Лук появился, хотя крафт не удался";
            if (c.Craft("Танк")) return "Рецепта «Танк» нет — Craft должен вернуть false";
            return null;
        }));

        list.Add(Run("2.5 GetMissing", () =>
        {
            var c = new CraftingSystem();
            c.AddResource("Железо", 1);
            var m = c.GetMissing("Меч");
            if (m == null) return "Вернули null вместо словаря";
            if (m.Count != 2) return $"Не хватает двух ресурсов, а в словаре {m.Count}";
            if (!m.TryGetValue("Железо", out int iron) || iron != 2) return "Железа не хватает 2 шт.";
            if (!m.TryGetValue("Дерево", out int wood) || wood != 1) return "Дерева не хватает 1 шт.";
            var none = c.GetMissing("Танк");
            if (none == null || none.Count != 0) return "Для несуществующего рецепта нужен пустой словарь";
            return null;
        }));

        list.Add(Run("2.6 GetCraftableRecipes", () =>
        {
            var c = new CraftingSystem();
            c.AddResource("Трава", 2); c.AddResource("Вода", 1);
            c.AddResource("Железо", 3); c.AddResource("Дерево", 1);
            var r = c.GetCraftableRecipes();
            if (r == null) return "Вернули null вместо списка";
            if (r.Count != 2 || !r.Contains("Меч") || !r.Contains("Зелье"))
                return "Ожидали [Меч, Зелье], получили [" + string.Join(", ", r) + "]";
            return null;
        }));

        list.Add(Run("2.7 БОНУС AddRecipe", () =>
        {
            var c = new CraftingSystem();
            var ing = new Dictionary<string, int> { { "Дерево", 2 }, { "Железо", 1 } };
            if (!c.AddRecipe("Щит", ing)) return "Новый рецепт не добавился";
            if (c.AddRecipe("Щит", ing)) return "Повторное добавление «Щит» должно вернуть false";
            ing["Дерево"] = 100;
            c.AddResource("Дерево", 2); c.AddResource("Железо", 1);
            if (!c.CanCraft("Щит")) return "Рецепт сломался, когда изменили словарь снаружи — сохраните копию";
            return null;
        }, bonus: true));

        list.Add(Run("2.8 БОНУС MaxCraftCount", () =>
        {
            var c = new CraftingSystem();
            c.AddResource("Железо", 10); c.AddResource("Дерево", 2);
            int n = c.MaxCraftCount("Меч");
            if (n != 2) return $"10 Железа и 2 Дерева → 2 Меча, получили {n}";
            if (c.GetAmount("Железо") != 10) return "MaxCraftCount не должен ничего списывать";
            if (c.MaxCraftCount("Танк") != 0) return "Для несуществующего рецепта нужно 0";
            return null;
        }, bonus: true));

        return list;
    }
}
