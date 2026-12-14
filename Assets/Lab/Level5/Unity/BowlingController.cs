using System;
using System.Collections.Generic;
using System.Text;
using UnityEngine;

// Ведёт партию: ждёт, пока шар остановится или уедет за кегли, считает сбитые кегли
// через PinSetter, передаёт их в BowlingGame.Roll и показывает табло.
// В конце партии пишет результат в Leaderboard. Готов — менять не нужно.
public class BowlingController : MonoBehaviour
{
    public BallLauncher ball;
    public PinSetter pins;
    public string playerName = "Игрок";
    [Tooltip("Где стоит первая кегля")]
    public float pinsZ = 16f;
    [Tooltip("Сколько секунд ждать, пока кегли докатятся")]
    public float settleTime = 2f;
    [Tooltip("Больше этого бросок не длится")]
    public float maxRollTime = 8f;

    BowlingGame game = new BowlingGame();
    readonly Leaderboard board = new Leaderboard();

    int frame = 1, ballInFrame = 1, downBefore, tenthFirst, lastKnocked = -1, gamesPlayed;
    float rollTimer, settleTimer;
    bool waiting, gameOver;
    string hint = "";
    HookBall hook;

    void Start()
    {
        if (ball != null) hook = ball.GetComponent<HookBall>();
    }

    void Update()
    {
        if (ball == null || pins == null) return;

        if (gameOver)
        {
            ball.canLaunch = false;
            if (LabInput.Down(LabKey.Dash)) NewGame();
            return;
        }

        if (!ball.IsLaunched) { ball.canLaunch = true; return; }
        ball.canLaunch = false;

        rollTimer += Time.deltaTime;
        if (!waiting)
        {
            Vector3 p = ball.transform.position;
            bool stopped = rollTimer > 1f && ball.Body.GetVelocity().magnitude < 0.05f;
            bool past = p.z > pinsZ + 2f || p.y < -1f;
            if (stopped || past || rollTimer > maxRollTime)
            {
                waiting = true;
                settleTimer = 0f;
            }
        }
        else
        {
            settleTimer += Time.deltaTime;
            if (settleTimer >= settleTime) FinishRoll();
        }
    }

    void FinishRoll()
    {
        waiting = false;
        rollTimer = 0f;
        hint = "";

        int down;
        try { down = pins.CountDown(); }
        catch (NotImplementedException)
        {
            hint = "Напишите PinSetter.IsDown и CountDown (задание 5.3)";
            ball.ResetBall();
            return;
        }

        int knocked = Mathf.Clamp(down - downBefore, 0, 10);
        lastKnocked = knocked;
        try { game.Roll(knocked); }
        catch (NotImplementedException) { hint = "Напишите BowlingGame.Roll (задание 5.1), иначе счёт не ведётся"; }

        bool reset = NextBall(knocked, down);
        try
        {
            if (reset) { pins.ResetPins(); downBefore = 0; }
            else { pins.ClearDownPins(); downBefore = down; }
        }
        catch (NotImplementedException) { hint = "Напишите PinSetter.ClearDownPins и ResetPins (задание 5.3)"; }

        ball.ResetBall();

        if (gameOver)
        {
            gamesPlayed++;
            try { board.AddResult(playerName, game.Score()); }
            catch (NotImplementedException) { }
        }
    }

    // Правила смены фреймов. Возвращает true, если кегли ставятся заново.
    bool NextBall(int knocked, int down)
    {
        if (frame < 10)
        {
            if (ballInFrame == 1 && down < 10) { ballInFrame = 2; return false; }
            frame++;
            ballInFrame = 1;
            return true;
        }

        // 10-й фрейм: после страйка или спэра — третий бросок
        if (ballInFrame == 1)
        {
            tenthFirst = knocked;
            ballInFrame = 2;
            return down >= 10;
        }
        if (ballInFrame == 2)
        {
            if (tenthFirst == 10) { ballInFrame = 3; return down >= 10; }
            if (tenthFirst + knocked >= 10) { ballInFrame = 3; return true; }
        }
        gameOver = true;
        return true;
    }

    void NewGame()
    {
        game = new BowlingGame();
        frame = 1;
        ballInFrame = 1;
        downBefore = 0;
        lastKnocked = -1;
        gameOver = false;
        hint = "";
        try { pins.ResetPins(); } catch (NotImplementedException) { }
        ball.ResetBall();
    }

    string Safe<T>(Func<T> f)
    {
        try { return f().ToString(); }
        catch (NotImplementedException) { return "—"; }
    }

    void OnGUI()
    {
        var sb = new StringBuilder();
        sb.AppendLine("Игрок: " + playerName);
        sb.AppendLine(gameOver ? "Игра окончена" : $"Фрейм {frame} из 10, бросок {ballInFrame}");
        sb.AppendLine("Счёт: " + Safe(() => game.Score()));
        if (lastKnocked >= 0) sb.AppendLine("Последний бросок: " + lastKnocked);
        if (ball != null) sb.AppendLine($"Сила: {ball.power:0} из {ball.maxPower:0}");
        if (hook != null) sb.AppendLine($"Подкрутка: {hook.spin:0.#}");
        try
        {
            List<int> totals = game.FrameTotals();
            if (totals != null && totals.Count > 0) sb.AppendLine("Табло: " + string.Join(" · ", totals));
        }
        catch (NotImplementedException) { }

        if (gamesPlayed > 0)
        {
            try
            {
                sb.AppendLine();
                sb.AppendLine($"Рекорд: {board.BestScore(playerName)}, среднее: {board.AverageScore(playerName):0.#}, игр: {board.GamesPlayed(playerName)}");
            }
            catch (NotImplementedException) { sb.AppendLine("Рекорды появятся после задания 5.2"); }
        }

        sb.AppendLine();
        sb.AppendLine(gameOver
            ? "Shift — новая игра"
            : "A/D — прицел, держите пробел — сила, отпустите — бросок, Q/E — подкрутка");
        if (!string.IsNullOrEmpty(hint)) sb.AppendLine(hint);

        var style = new GUIStyle(GUI.skin.box) { alignment = TextAnchor.UpperLeft, fontSize = 16, wordWrap = true };
        GUI.Box(new Rect(10, 10, 420, 250), sb.ToString(), style);
    }
}
