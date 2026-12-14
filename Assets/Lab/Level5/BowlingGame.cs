using System;
using System.Collections.Generic;

// ЗАДАНИЕ 5.1. Счёт в боулинге.
// Все броски игрока лежат по порядку в списке rolls: сколько кеглей сбил каждый бросок.
// Меняйте только строки «// ваш код здесь» и throw под ними.
public class BowlingGame
{
    // Броски по порядку. Например, страйк и потом 3 и 4: [10, 3, 4]
    readonly List<int> rolls = new List<int>();

    // Готово: бросок с номером index или 0, если такого броска ещё нет.
    // Пользуйтесь им вместо rolls[i] — тогда незаконченная игра не вызовет ошибку.
    public int RollAt(int index)
    {
        return index >= 0 && index < rolls.Count ? rolls[index] : 0;
    }

    // Добавить бросок. Если pins меньше 0 или больше 10 — ничего не добавлять и вернуть false.
    public bool Roll(int pins)
    {
        // ваш код здесь
        throw new NotImplementedException();
    }

    // Сколько бросков сделано
    public int RollCount()
    {
        // ваш код здесь
        throw new NotImplementedException();
    }

    // Бросок i существует и сбил все 10 кеглей
    public bool IsStrike(int i)
    {
        // ваш код здесь
        throw new NotImplementedException();
    }

    // Бросок i не страйк, а броски i и i + 1 вместе сбили 10 кеглей
    public bool IsSpare(int i)
    {
        // ваш код здесь
        throw new NotImplementedException();
    }

    // Очки за все сыгранные фреймы.
    // Подсказка: цикл по фреймам от 0 до 9, номер броска i.
    // Страйк: 10 + два следующих броска, i += 1. Спэр: 10 + один следующий, i += 2. Иначе сумма двух, i += 2.
    public int Score()
    {
        // ваш код здесь
        throw new NotImplementedException();
    }

    // Игра закончена: сыграны все 10 фреймов (в 10-м после страйка или спэра — три броска)
    public bool IsGameOver()
    {
        // ваш код здесь
        throw new NotImplementedException();
    }

    // ★ БОНУС. Накопленный счёт после каждого сыгранного фрейма, как на табло.
    // 10, 3, 4 → [17, 24]
    public List<int> FrameTotals()
    {
        // ваш код здесь
        throw new NotImplementedException();
    }
}
