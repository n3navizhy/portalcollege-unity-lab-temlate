using System;
using System.Collections.Generic;

// ЗАДАНИЕ 4.2. Бой. Методы принимают IDamageable — им всё равно, ящик это, гоблин или другой герой.
public static class Battle
{
    // 4.2.3. Герой бьёт цель: цель получает урон, равный атаке героя (hero.Attack).
    // Мёртвую цель не бьём.
    public static void Hit(Hero hero, IDamageable target)
    {
        throw new NotImplementedException();
    }

    // 4.2.4. Герой бьёт ВСЕ живые цели из списка по одному разу.
    // Вернуть, сколько целей погибло именно от этой атаки.
    public static int HitAll(Hero hero, List<IDamageable> targets)
    {
        throw new NotImplementedException();
    }

    // 4.2.5. Новый список только живых целей.
    public static List<IDamageable> Alive(List<IDamageable> targets)
    {
        throw new NotImplementedException();
    }

    // 4.2.6 БОНУС. Живая цель с наименьшим Health. Если живых нет — null.
    public static IDamageable Weakest(List<IDamageable> targets)
    {
        throw new NotImplementedException();
    }
}
