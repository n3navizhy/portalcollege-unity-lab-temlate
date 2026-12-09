using System;
using System.Collections.Generic;

// Автопроверка уровня 4 (наследование и интерфейсы). Студентам менять не нужно.
// Не зависит от Unity: эти же проверки запускаются на GitHub.
public static class LabChecks4
{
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

    static Hero NewHero() => new Hero("Артур", 100, 5);

    public static List<CheckResult> Level4()
    {
        var list = new List<CheckResult>();

        // ---------- 4.1 ----------
        list.Add(Run("4.1 Weapon.Use: герой берёт оружие", () =>
        {
            var hero = NewHero();
            var sword = new Weapon("Меч", 5f, 100, 7);
            Item asItem = sword;   // оружие — это предмет
            string msg = asItem.Use(hero);
            if (hero.EquippedWeapon != sword) return "После Use оружие не оказалось в руках героя (hero.EquippedWeapon)";
            if (hero.Attack != 12) return $"Атака должна стать 5 + 7 = 12, а она {hero.Attack}";
            if (string.IsNullOrWhiteSpace(msg)) return "Use должен вернуть сообщение";
            return null;
        }));

        list.Add(Run("4.1 Armor.Use: защита ставится, а не складывается", () =>
        {
            var hero = NewHero();
            new Armor("Кожанка", 3f, 40, 2).Use(hero);
            var mail = new Armor("Кольчуга", 10f, 150, 5);
            string msg = mail.Use(hero);
            if (hero.Defense != 5) return $"После кольчуги защита должна быть 5, а она {hero.Defense}";
            if (mail.Type != "броня") return "Тип брони должен быть \"броня\"";
            if (string.IsNullOrWhiteSpace(msg)) return "Use должен вернуть сообщение";
            return null;
        }));

        list.Add(Run("4.1 Potion.Use: лечит, но не выше максимума", () =>
        {
            var hero = NewHero();
            hero.TakeDamage(50);
            var potion = new Potion("Зелье", 0.5f, 20, 30);
            potion.Use(hero);
            if (hero.Health != 80) return $"50 + 30 = 80, а здоровье {hero.Health}";
            potion.Use(hero);
            if (hero.Health != 100) return $"Здоровье не может быть выше максимума 100, а оно {hero.Health}";
            return null;
        }));

        list.Add(Run("4.1 ItemActions.UseAll: у каждого предмета свой Use", () =>
        {
            var hero = NewHero();
            hero.TakeDamage(40);
            var items = new List<Item>
            {
                new Potion("Зелье", 0.5f, 20, 25),
                new Weapon("Топор", 6f, 90, 9),
                new Armor("Шлем", 2f, 50, 3),
                new Item("Камень", "мусор", 1f, 0)
            };
            var msgs = ItemActions.UseAll(hero, items);
            if (msgs == null || msgs.Count != 4) return "Должно вернуться 4 сообщения — по одному на предмет";
            if (hero.Health != 85) return $"Зелье должно было вылечить до 85, здоровье {hero.Health}";
            if (hero.Attack != 14) return $"Топор должен дать атаку 14, а она {hero.Attack}";
            if (hero.Defense != 3) return $"Шлем должен дать защиту 3, а она {hero.Defense}";
            return null;
        }));

        list.Add(Run("4.1 ItemActions.TotalDamage", () =>
        {
            var items = new List<Item>
            {
                new Weapon("Меч", 5f, 100, 7), new Potion("Зелье", 0.5f, 20, 25), new Weapon("Лук", 3f, 80, 4)
            };
            int d = ItemActions.TotalDamage(items);
            if (d != 11) return $"Меч 7 + Лук 4 = 11, получили {d}";
            if (ItemActions.TotalDamage(new List<Item>()) != 0) return "Для пустого списка нужен 0";
            return null;
        }));

        list.Add(Run("4.1 БОНУС ItemActions.BestWeapon", () =>
        {
            var bow = new Weapon("Лук", 3f, 80, 4);
            var axe = new Weapon("Топор", 6f, 90, 9);
            var best = ItemActions.BestWeapon(new List<Item> { bow, new Potion("Зелье", 0.5f, 20, 25), axe });
            if (best != axe) return "Лучшее оружие — Топор (9)";
            if (ItemActions.BestWeapon(new List<Item> { new Potion("Зелье", 0.5f, 20, 25) }) != null)
                return "Если оружия нет — нужно вернуть null";
            return null;
        }, bonus: true));

        // ---------- 4.2 ----------
        list.Add(Run("4.2 Crate: прочность и IsAlive", () =>
        {
            IDamageable crate = new Crate(3);
            if (!crate.IsAlive) return "Целый ящик должен быть жив (IsAlive)";
            crate.TakeDamage(2);
            if (crate.Health != 1) return $"3 − 2 = 1, а Health {crate.Health}";
            crate.TakeDamage(-5);
            if (crate.Health != 1) return "Отрицательный урон не должен лечить ящик";
            crate.TakeDamage(10);
            if (crate.Health != 0) return $"Health не может быть меньше 0, а он {crate.Health}";
            if (crate.IsAlive) return "Разбитый ящик не должен быть жив";
            return null;
        }));

        list.Add(Run("4.2 Goblin: броня уменьшает урон, минимум 1", () =>
        {
            IDamageable g = new Goblin("Гоблин", 10, 3);
            g.TakeDamage(5);
            if (g.Health != 8) return $"Урон 5 − броня 3 = 2, здоровье должно быть 8, а оно {g.Health}";
            g.TakeDamage(2);
            if (g.Health != 7) return $"Урон меньше брони — всё равно 1, здоровье должно быть 7, а оно {g.Health}";
            g.TakeDamage(100);
            if (g.Health != 0 || g.IsAlive) return "После огромного урона гоблин должен погибнуть с Health = 0";
            return null;
        }));

        list.Add(Run("4.2 Battle.Hit", () =>
        {
            var hero = NewHero();
            var crate = new Crate(3);
            Battle.Hit(hero, crate);
            if (crate.IsAlive) return "Атака 5 должна разбить ящик с прочностью 3";
            var g = new Goblin("Гоблин", 10, 2);
            Battle.Hit(hero, g);
            if (g.Health != 7) return $"Атака 5 − броня 2 = 3, у гоблина должно остаться 7, а осталось {g.Health}";
            return null;
        }));

        list.Add(Run("4.2 Battle.HitAll: считает погибших от этой атаки", () =>
        {
            var hero = NewHero();
            var targets = new List<IDamageable> { new Crate(3), new Crate(10), new Goblin("Гоблин", 10, 2) };
            int dead1 = Battle.HitAll(hero, targets);
            if (dead1 != 1) return $"После первой атаки погибает 1 ящик, а вернули {dead1}";
            int dead2 = Battle.HitAll(hero, targets);
            if (dead2 != 1) return $"После второй атаки погибает второй ящик (уже мёртвый не считается), а вернули {dead2}";
            if (targets[2].Health != 4) return $"Гоблин получил 2 удара по 3 — должно остаться 4, а осталось {targets[2].Health}";
            return null;
        }));

        list.Add(Run("4.2 Battle.Alive", () =>
        {
            var a = new Crate(1); var b = new Crate(5); var c = new Goblin("Гоблин", 3, 0);
            a.TakeDamage(1);
            var alive = Battle.Alive(new List<IDamageable> { a, b, c });
            if (alive == null || alive.Count != 2 || alive.Contains(a)) return "Живых должно быть 2: второй ящик и гоблин";
            return null;
        }));

        list.Add(Run("4.2 БОНУС Battle.Weakest", () =>
        {
            var a = new Crate(1); var b = new Crate(5); var c = new Goblin("Гоблин", 3, 0);
            a.TakeDamage(1);
            var w = Battle.Weakest(new List<IDamageable> { a, b, c });
            if (w != c) return "Самый слабый из живых — гоблин (3). Мёртвых не учитываем";
            if (Battle.Weakest(new List<IDamageable> { a }) != null) return "Если живых нет — нужно вернуть null";
            return null;
        }, bonus: true));

        return list;
    }
}
