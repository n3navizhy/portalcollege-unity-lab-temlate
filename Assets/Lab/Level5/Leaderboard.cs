using System;
using System.Collections.Generic;

// ЗАДАНИЕ 5.2. Таблица рекордов группы.
// Ключ словаря — имя игрока, значение — список очков за все его игры.
// Меняйте только строки «// ваш код здесь» и throw под ними.
public class Leaderboard
{
    readonly Dictionary<string, List<int>> results = new Dictionary<string, List<int>>();

    // Готово: сколько игроков в таблице
    public int PlayerCount => results.Count;

    // Добавить очки игроку. Если игрока ещё нет — сначала создать для него пустой список.
    public void AddResult(string player, int score)
    {
        // ваш код здесь
        throw new NotImplementedException();
    }

    // Сколько игр сыграл игрок. Нет такого игрока → 0
    public int GamesPlayed(string player)
    {
        // ваш код здесь
        throw new NotImplementedException();
    }

    // Лучший результат игрока. Нет такого игрока → 0
    public int BestScore(string player)
    {
        // ваш код здесь
        throw new NotImplementedException();
    }

    // Средний результат игрока. Нет такого игрока → 0
    public double AverageScore(string player)
    {
        // ваш код здесь
        throw new NotImplementedException();
    }

    // Игрок с самым высоким лучшим результатом. Словарь пуст → null.
    // При равенстве — тот, чьё имя раньше по алфавиту (string.CompareOrdinal).
    public string Champion()
    {
        // ваш код здесь
        throw new NotImplementedException();
    }

    // Имена n лучших игроков по лучшему результату, от большего к меньшему.
    // При равенстве — по алфавиту. Если игроков меньше n — вернуть всех.
    public List<string> Top(int n)
    {
        // ваш код здесь
        throw new NotImplementedException();
    }

    // ★ БОНУС. Имена игроков, у кого средний результат выше average, по алфавиту.
    public List<string> PlayersAbove(double average)
    {
        // ваш код здесь
        throw new NotImplementedException();
    }
}
