namespace TicTacToe;

public sealed class ConsoleGame(TextReader input, TextWriter output)
{
    public void Run()
    {
        var game = new Game();
        output.WriteLine("КРЕСТИКИ-НОЛИКИ");
        output.WriteLine("Два игрока: X и O. Первым ходит X.");
        output.WriteLine("Введите номер клетки 1–9. Для выхода: q.");
        Render(game);
        while (true)
        {
            output.Write($"Ход игрока {game.CurrentPlayer}: ");
            string? line = input.ReadLine();
            if (line is null || line.Trim().Equals("q", StringComparison.OrdinalIgnoreCase))
            {
                output.WriteLine("Игра завершена.");
                return;
            }
            if (!game.TryMove(game.CurrentPlayer, line, out string error))
            {
                output.WriteLine(error);
                continue;
            }
            Render(game);
            if (game.IsFinished)
            {
                output.WriteLine(game.IsDraw ? "Ничья!" : $"Победил игрок {game.Winner}!");
                if (!AskRestart()) return;
                game.Restart();
                output.WriteLine("Новая партия. Первым ходит X.");
                Render(game);
            }
        }
    }

    private bool AskRestart()
    {
        while (true)
        {
            output.Write("Начать новую партию? (да/нет): ");
            string? answer = input.ReadLine()?.Trim().ToLowerInvariant();
            if (answer is "да" or "д" or "y" or "yes") return true;
            if (answer is null or "нет" or "н" or "n" or "no" or "q")
            {
                output.WriteLine("Игра завершена.");
                return false;
            }
            output.WriteLine("Введите «да» или «нет».");
        }
    }

    private void Render(Game game)
    {
        output.WriteLine();
        for (int row = 0; row < 3; row++)
        {
            string[] cells = new string[3];
            for (int col = 0; col < 3; col++)
            {
                int position = row * 3 + col + 1;
                char value = game.GetCell(position);
                cells[col] = value == ' ' ? position.ToString() : value.ToString();
            }
            output.WriteLine($" {string.Join(" | ", cells)} ");
            if (row < 2) output.WriteLine("---+---+---");
        }
        output.WriteLine();
    }
}
