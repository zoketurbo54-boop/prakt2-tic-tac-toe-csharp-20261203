namespace TicTacToe;

public sealed class Game
{
    private readonly char[] cells = Enumerable.Repeat(' ', 9).ToArray();
    public char CurrentPlayer { get; private set; } = 'X';
    public char Winner { get; private set; } = ' ';
    public bool IsDraw => Winner == ' ' && cells.All(cell => cell != ' ');
    public bool IsFinished => Winner != ' ' || IsDraw;
    private static readonly int[][] WinningLines =
    [
        [0, 1, 2], [3, 4, 5], [6, 7, 8],
        [0, 3, 6], [1, 4, 7], [2, 5, 8],
        [0, 4, 8], [2, 4, 6]
    ];

    public void Restart()
    {
        Array.Fill(cells, ' ');
        CurrentPlayer = 'X';
        Winner = ' ';
    }

    public char GetCell(int position)
    {
        if (position is < 1 or > 9)
            throw new ArgumentOutOfRangeException(nameof(position));
        return cells[position - 1];
    }

    public bool TryMove(char player, string? input, out string error)
    {
        if (IsFinished)
        {
            error = "Партия завершена. Новые ходы запрещены.";
            return false;
        }
        if (!int.TryParse(input, out int position) || position is < 1 or > 9)
        {
            error = "Введите номер клетки — целое число от 1 до 9.";
            return false;
        }
        if (player is not ('X' or 'O'))
        {
            error = "Допустимые знаки игроков: X и O.";
            return false;
        }
        if (player != CurrentPlayer)
        {
            error = $"Сейчас ход игрока {CurrentPlayer}.";
            return false;
        }
        if (cells[position - 1] != ' ')
        {
            error = "Клетка уже занята. Выберите другую.";
            return false;
        }
        cells[position - 1] = player;
        foreach (int[] line in WinningLines)
        {
            if (line.All(index => cells[index] == player))
            {
                Winner = player;
                break;
            }
        }
        if (!IsFinished) CurrentPlayer = player == 'X' ? 'O' : 'X';
        error = string.Empty;
        return true;
    }
}
