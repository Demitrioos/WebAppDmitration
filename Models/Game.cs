using System.Security.Cryptography;
using System.Text;

namespace WebAppDmitration.Models;

public class Game
{
    public List<string> moves = new() { "Rock", "Paper", "Scissors" };
    public List<List<int>> winTable = new();
    public int round;
    public int? playerMove;
    public int? GetComputerMove() => playerMove == null ? null : bot;
    public string? GetKey() => playerMove == null ? null : Convert.ToHexString(key);
    public string tag = "";
    public int playerWins;
    public int botWins;
    public string result = "Твой ход!";
    private int bot;
    private byte[] key = Array.Empty<byte>();

    public Game()
    {
        FillWinTable();
        StartRound();
    }

    public void FillWinTable()
    {
        winTable.Clear();
        int winsPerMove = (moves.Count - 1) / 2;
        for (int i = 0; i < moves.Count; i++)
        {
            List<int> wins = new();
            for (int j = i - 1, k = 0; k < winsPerMove; j--, k++)
            {
                if (j < 0) j = moves.Count - 1;
                wins.Add(j);
            }
            winTable.Add(wins);
        }
    }

    public bool TryApply(List<string> draft)
    {
        var next = draft.Select(s => s.Trim()).ToList();
        if (next.Count < 3 || next.Count % 2 == 0 || next.Any(string.IsNullOrWhiteSpace)
            || next.Distinct(StringComparer.OrdinalIgnoreCase).Count() != next.Count)
            return false;

        bool resize = next.Count != moves.Count;
        moves = next;
        if (resize) FillWinTable();
        StartRound();
        return true;
    }

    public void StartRound()
    {
        round++;
        playerMove = null;
        result = "Твой ход!";
        bot = RandomNumberGenerator.GetInt32(moves.Count);
        key = RandomNumberGenerator.GetBytes(32);
        tag = Convert.ToHexString(HMACSHA256.HashData(key, Encoding.UTF8.GetBytes(moves[bot])));
    }

    public void Play(int player)
    {
        if (playerMove != null || player < 0 || player >= moves.Count) return;
        playerMove = player;
        GameResult outcome = DetermineWinner(player, bot);
        if (outcome == GameResult.Win) playerWins++;
        if (outcome == GameResult.Lose) botWins++;
        result = outcome switch
        {
            GameResult.Draw => "Ничья!",
            GameResult.Win => "Ты победил!",
            _ => "Бот победил..."
        };
    }

    public enum GameResult { Draw, Win, Lose }

    public GameResult DetermineWinner(int player, int computer)
    {
        if (player == computer) return GameResult.Draw;
        if (winTable[player].Contains(computer)) return GameResult.Win;
        return GameResult.Lose;
    }

    // Меняем ровно две позиции в редактируемой копии списка
    public static void SwapMoves(List<string> draft, int first, int second)
    {
        (draft[first], draft[second]) = (draft[second], draft[first]);
    }
}
