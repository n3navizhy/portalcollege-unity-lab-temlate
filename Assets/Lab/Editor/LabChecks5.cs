using System;
using System.Collections.Generic;

// Автопроверка уровня 5 (боулинг: счёт и таблица рекордов). Студентам менять не нужно.
// Не зависит от Unity: эти же проверки запускаются на GitHub.
public static class LabChecks5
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

    static BowlingGame Game(params int[] rolls)
    {
        var g = new BowlingGame();
        foreach (int p in rolls) g.Roll(p);
        return g;
    }

    static int[] Repeat(int value, int count)
    {
        var a = new int[count];
        for (int i = 0; i < count; i++) a[i] = value;
        return a;
    }

    static int[] Times(int[] part, int count)
    {
        var list = new List<int>();
        for (int i = 0; i < count; i++) list.AddRange(part);
        return list.ToArray();
    }

    static int[] Concat(params int[][] parts)
    {
        var list = new List<int>();
        foreach (var p in parts) list.AddRange(p);
        return list.ToArray();
    }

    static string ScoreIs(string what, int expected, params int[] rolls)
    {
        int got = Game(rolls).Score();
        return got == expected ? null : $"{what}: должно быть {expected}, а получилось {got}";
    }

    static string Names(List<string> list) => list == null ? "null" : "[" + string.Join(", ", list) + "]";

    static bool Same(List<string> got, params string[] expected)
    {
        if (got == null || got.Count != expected.Length) return false;
        for (int i = 0; i < expected.Length; i++) if (got[i] != expected[i]) return false;
        return true;
    }

    static Leaderboard Board()
    {
        var b = new Leaderboard();
        b.AddResult("Аня", 120);
        b.AddResult("Аня", 90);
        b.AddResult("Борис", 150);
        b.AddResult("Вика", 120);
        return b;
    }

    public static List<CheckResult> Level5()
    {
        var list = new List<CheckResult>();

        // ---------- 5.1 ----------
        list.Add(Run("5.1 Roll и RollCount", () =>
        {
            var g = new BowlingGame();
            if (!g.Roll(3)) return "Roll(3) должен вернуть true";
            if (g.Roll(11)) return "Roll(11) должен вернуть false: кеглей всего 10";
            if (g.Roll(-1)) return "Roll(-1) должен вернуть false";
            if (g.RollCount() != 1) return $"После Roll(3), Roll(11), Roll(-1) в списке должен быть 1 бросок, а их {g.RollCount()}";
            if (g.RollAt(0) != 3) return "Первый бросок должен быть 3";
            g.Roll(10);
            if (g.RollCount() != 2) return "Roll(10) — честный страйк, его тоже нужно добавить";
            return null;
        }));

        list.Add(Run("5.1 IsStrike и IsSpare", () =>
        {
            var g = Game(10, 7, 3, 4);
            if (!g.IsStrike(0)) return "Броски 10, 7, 3, 4: IsStrike(0) должен быть true";
            if (g.IsStrike(1)) return "IsStrike(1) должен быть false: там 7";
            if (g.IsStrike(10)) return "IsStrike(10) должен быть false: такого броска нет";
            if (!g.IsSpare(1)) return "7 и 3 — спэр, IsSpare(1) должен быть true";
            if (g.IsSpare(0)) return "IsSpare(0) должен быть false: страйк — это не спэр";
            if (g.IsSpare(3)) return "IsSpare(3) должен быть false: после 4 бросков ещё нет";
            if (!Game(0, 10).IsSpare(0)) return "0 и 10 — это спэр, а не страйк";
            return null;
        }));

        list.Add(Run("5.1 Score: обычные фреймы", () =>
            ScoreIs("20 бросков по 0", 0, Repeat(0, 20))
            ?? ScoreIs("20 бросков по 1", 20, Repeat(1, 20))
            ?? ScoreIs("9, 0 десять раз", 90, Times(new[] { 9, 0 }, 10))
            ?? ScoreIs("Недоигранная партия 3, 4, 2", 9, 3, 4, 2)));

        list.Add(Run("5.1 Score: спэр", () =>
            ScoreIs("5, 5, 3, дальше нули", 16, Concat(new[] { 5, 5, 3 }, Repeat(0, 17)))
            ?? ScoreIs("21 бросок по 5", 150, Repeat(5, 21))));

        list.Add(Run("5.1 Score: страйк", () =>
            ScoreIs("10, 3, 4, дальше нули", 24, Concat(new[] { 10, 3, 4 }, Repeat(0, 16)))
            ?? ScoreIs("12 страйков", 300, Repeat(10, 12))
            ?? ScoreIs("9 нулевых фреймов и 10, 10, 10 в последнем", 30, Concat(Repeat(0, 18), new[] { 10, 10, 10 }))));

        list.Add(Run("5.1 IsGameOver", () =>
        {
            if (new BowlingGame().IsGameOver()) return "Пустая игра не может быть закончена";
            if (Game(Repeat(1, 19)).IsGameOver()) return "После 19 бросков по 1 игра ещё идёт";
            if (!Game(Repeat(1, 20)).IsGameOver()) return "После 20 бросков по 1 игра должна закончиться";
            var spare10 = Concat(Repeat(0, 18), new[] { 5, 5 });
            if (Game(spare10).IsGameOver()) return "После спэра в 10-м фрейме положен третий бросок";
            if (!Game(Concat(spare10, new[] { 3 })).IsGameOver()) return "Спэр и третий бросок в 10-м фрейме — игра окончена";
            if (Game(Repeat(10, 11)).IsGameOver()) return "11 страйков — ещё один бросок впереди";
            if (!Game(Repeat(10, 12)).IsGameOver()) return "12 страйков — игра окончена";
            return null;
        }));

        list.Add(Run("5.1★ FrameTotals", () =>
        {
            var t = Game(10, 3, 4).FrameTotals();
            if (t == null || t.Count != 2 || t[0] != 17 || t[1] != 24)
                return "10, 3, 4 → должно быть [17, 24], а получилось " + (t == null ? "null" : "[" + string.Join(", ", t) + "]");
            var ones = Game(Repeat(1, 20)).FrameTotals();
            if (ones == null || ones.Count != 10 || ones[9] != 20) return "20 бросков по 1 → 10 чисел, последнее 20";
            if (ones[4] != 10) return "20 бросков по 1 → после 5-го фрейма должно быть 10";
            var empty = new BowlingGame().FrameTotals();
            if (empty == null || empty.Count != 0) return "Пустая игра → пустой список";
            return null;
        }, bonus: true));

        // ---------- 5.2 ----------
        list.Add(Run("5.2 AddResult и GamesPlayed", () =>
        {
            var b = Board();
            if (b.GamesPlayed("Аня") != 2) return $"Аня сыграла 2 игры, а GamesPlayed вернул {b.GamesPlayed("Аня")}";
            if (b.GamesPlayed("Борис") != 1) return "Борис сыграл 1 игру";
            if (b.GamesPlayed("Гоша") != 0) return "Гоши нет в таблице → 0";
            if (b.PlayerCount != 3) return $"В таблице должно быть 3 игрока, а их {b.PlayerCount}";
            return null;
        }));

        list.Add(Run("5.2 BestScore и AverageScore", () =>
        {
            var b = Board();
            if (b.BestScore("Аня") != 120) return $"Лучший у Ани 120, а BestScore вернул {b.BestScore("Аня")}";
            if (b.BestScore("Гоша") != 0) return "Гоши нет в таблице → BestScore 0";
            if (Math.Abs(b.AverageScore("Аня") - 105.0) > 0.001) return $"Среднее у Ани (120 и 90) — 105, а получилось {b.AverageScore("Аня")}";
            var c = new Leaderboard();
            c.AddResult("Азат", 120); c.AddResult("Азат", 95);
            if (Math.Abs(c.AverageScore("Азат") - 107.5) > 0.001) return "Среднее 120 и 95 — 107.5. Делите как double, а не как int";
            if (b.AverageScore("Гоша") != 0) return "Гоши нет в таблице → AverageScore 0";
            return null;
        }));

        list.Add(Run("5.2 Champion", () =>
        {
            if (new Leaderboard().Champion() != null) return "Пустая таблица → null";
            var b = Board();
            if (b.Champion() != "Борис") return $"Чемпион — Борис (150), а получилось {b.Champion()}";
            b.AddResult("Аня", 150);
            if (b.Champion() != "Аня") return "У Ани и Бориса по 150: чемпион тот, чьё имя раньше по алфавиту, — Аня";
            return null;
        }));

        list.Add(Run("5.2 Top", () =>
        {
            var b = Board();
            var top3 = b.Top(3);
            if (!Same(top3, "Борис", "Аня", "Вика")) return "Top(3) должен быть [Борис, Аня, Вика], а получилось " + Names(top3);
            var top1 = b.Top(1);
            if (!Same(top1, "Борис")) return "Top(1) должен быть [Борис], а получилось " + Names(top1);
            var top10 = b.Top(10);
            if (top10 == null || top10.Count != 3) return "Игроков 3, поэтому Top(10) должен вернуть всех троих";
            var top0 = b.Top(0);
            if (top0 == null || top0.Count != 0) return "Top(0) → пустой список";
            return null;
        }));

        list.Add(Run("5.2★ PlayersAbove", () =>
        {
            var b = Board();
            var above = b.PlayersAbove(110);
            if (!Same(above, "Борис", "Вика")) return "Среднее выше 110 у Бориса и Вики, ожидалось [Борис, Вика], а получилось " + Names(above);
            var none = b.PlayersAbove(200);
            if (none == null || none.Count != 0) return "Выше 200 никого нет → пустой список";
            return null;
        }, bonus: true));

        return list;
    }
}
