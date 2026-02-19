namespace ChallengeSnoop.Logic;

public interface IGameLogicService
{
    bool IsValidMove(List<string?> board, int position);
    bool CheckWinner(List<string?> board, string player);
    bool IsBoardFull(List<string?> board);
    string GetWinningPlayer(List<string?> board);
}

public class GameLogicService : IGameLogicService
{
    private readonly int[][] _winningCombinations = new int[][]
    {
        new int[] { 0, 1, 2 },
        new int[] { 3, 4, 5 },
        new int[] { 6, 7, 8 },
        new int[] { 0, 3, 6 },
        new int[] { 1, 4, 7 },
        new int[] { 2, 5, 8 },
        new int[] { 0, 4, 8 },
        new int[] { 2, 4, 6 }
    };

    public bool IsValidMove(List<string?> board, int position)
    {
        if (position < 0 || position >= 9)
            return false;

        return board[position] == null;
    }

    public bool CheckWinner(List<string?> board, string player)
    {
        foreach (var combination in _winningCombinations)
        {
            if (board[combination[0]] == player &&
                board[combination[1]] == player &&
                board[combination[2]] == player)
                return true;
        }

        return false;
    }

    public bool IsBoardFull(List<string?> board)
    {
        return board.All(cell => cell != null);
    }

    public string GetWinningPlayer(List<string?> board)
    {
        if (CheckWinner(board, "X"))
            return "X";

        if (CheckWinner(board, "O"))
            return "O";

        return string.Empty;
    }
}
