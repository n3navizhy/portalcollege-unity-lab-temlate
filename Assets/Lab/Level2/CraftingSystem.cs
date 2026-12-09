using System;
using System.Collections.Generic;

// УРОВЕНЬ 2. «Система крафта» — работа со словарями Dictionary.
// resources — склад: ключ = название ресурса, значение = количество.
// recipes   — рецепты: ключ = что крафтим, значение = словарь ингредиентов (ресурс → сколько нужно).
// Замените каждую строку  throw new NotImplementedException();  своим кодом.
// Проверка: меню «Лаборатория → Открыть лабораторку» → «Проверить уровень 2».
public class CraftingSystem
{
    private Dictionary<string, int> resources = new Dictionary<string, int>();
    private Dictionary<string, Dictionary<string, int>> recipes = new Dictionary<string, Dictionary<string, int>>();

    public IReadOnlyDictionary<string, int> Resources => resources;

    public CraftingSystem()
    {
        // Стартовые рецепты (уже готово)
        recipes["Меч"] = new Dictionary<string, int> { { "Железо", 3 }, { "Дерево", 1 } };
        recipes["Зелье"] = new Dictionary<string, int> { { "Трава", 2 }, { "Вода", 1 } };
        recipes["Лук"] = new Dictionary<string, int> { { "Дерево", 3 }, { "Нить", 2 } };
    }

    // Задача 2.1. Добавить ресурс на склад.
    // Если ресурс уже есть — увеличить количество, если нет — создать запись.
    // Если amount <= 0 — ничего не делать.
    public void AddResource(string name, int amount)
    {
        throw new NotImplementedException();
    }

    // Задача 2.2. Сколько ресурса на складе. Если такого нет — 0.
    // Подсказка: resources.TryGetValue(name, out int value)
    public int GetAmount(string name)
    {
        throw new NotImplementedException();
    }

    // Задача 2.3. Хватает ли ресурсов на рецепт?
    // Если рецепта нет в recipes — вернуть false.
    // Подсказка: foreach (var pair in recipes[recipeName]) { pair.Key — ресурс, pair.Value — сколько нужно }
    public bool CanCraft(string recipeName)
    {
        throw new NotImplementedException();
    }

    // Задача 2.4. Скрафтить предмет.
    // Если не хватает ресурсов — вернуть false и НИЧЕГО не списывать.
    // Иначе: списать ингредиенты (если количество стало 0 — удалить ключ из словаря),
    // добавить готовый предмет на склад (+1) и вернуть true.
    public bool Craft(string recipeName)
    {
        throw new NotImplementedException();
    }

    // Задача 2.5. Чего не хватает для рецепта: новый словарь «ресурс → сколько ещё нужно».
    // В словарь попадают только ресурсы, которых не хватает.
    // Если рецепта нет — вернуть пустой словарь.
    public Dictionary<string, int> GetMissing(string recipeName)
    {
        throw new NotImplementedException();
    }

    // Задача 2.6. Список названий рецептов, которые можно скрафтить прямо сейчас.
    public List<string> GetCraftableRecipes()
    {
        throw new NotImplementedException();
    }

    // БОНУС 2.7. Добавить новый рецепт. Если рецепт с таким именем уже есть — вернуть false.
    // Важно: сохраните КОПИЮ словаря ingredients (new Dictionary<string, int>(ingredients)),
    // чтобы изменения снаружи не ломали рецепт.
    public bool AddRecipe(string recipeName, Dictionary<string, int> ingredients)
    {
        throw new NotImplementedException();
    }

    // БОНУС 2.8. Сколько раз подряд можно скрафтить рецепт из текущих ресурсов (не крафтя).
    // Пример: Меч = 3 Железа + 1 Дерево; на складе 10 Железа и 2 Дерева → 2.
    // Если рецепта нет — 0.
    public int MaxCraftCount(string recipeName)
    {
        throw new NotImplementedException();
    }
}
