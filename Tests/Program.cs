using TicTacToe;

int checks = 0;
void Check(bool condition, string message)
{
    checks++;
    if (!condition) throw new Exception(message);
}

foreach (string? input in new[] { null, "", "abc", "0", "10", "-1", "1.5", "9999999999999999" })
{
    var invalid = new Game();
    Check(!invalid.TryMove('X', input, out _), "Принят неверный ввод");
    Check(Enumerable.Range(1, 9).All(p => invalid.GetCell(p) == ' '), "Неверный ввод изменил поле");
}
var occupied = new Game();
Check(occupied.TryMove('X', "1", out _), "Отказ в корректном ходе");
Check(!occupied.TryMove('O', "1", out _), "Разрешена занятая клетка");
Check(occupied.GetCell(1) == 'X', "Занятая клетка перезаписана");
Check(!new Game().TryMove('Z', "1", out _), "Принят неверный знак");

var turns = new Game();
Check(turns.CurrentPlayer == 'X', "Первым должен ходить X");
Check(!turns.TryMove('O', "1", out _), "O пошел вне очереди");
Check(turns.TryMove('X', "1", out _), "Первый ход X");
Check(turns.CurrentPlayer == 'O', "Ход не передан O");
Check(!turns.TryMove('X', "2", out _), "X пошел второй раз подряд");
Check(!turns.TryMove('O', "1", out _), "Ход в занятую клетку");
Check(turns.CurrentPlayer == 'O', "Неверный ввод передал ход");
Check(turns.TryMove('O', "2", out _), "Корректный ход O");
Check(turns.CurrentPlayer == 'X', "Ход не возвращен X");
Check(turns.GetCell(1) == 'X' && turns.GetCell(2) == 'O', "Неверные знаки");
var transcript = new StringWriter();
new ConsoleGame(new StringReader("abc\n1\n1\n2\nq\n"), transcript).Run();
Check(transcript.ToString().Contains("Клетка уже занята"), "Нет сообщения о занятой клетке");
Check(transcript.ToString().Contains("X | O | 3"), "Консоль не показывает ходы");

int[][] winningLines =
[
    [1, 2, 3], [4, 5, 6], [7, 8, 9],
    [1, 4, 7], [2, 5, 8], [3, 6, 9],
    [1, 5, 9], [3, 5, 7]
];
foreach (int[] line in winningLines)
{
    int[] other = Enumerable.Range(1, 9).Except(line).ToArray();
    var xGame = new Game();
    int[] xMoves = [line[0], other[0], line[1], other[1], line[2]];
    foreach (int pos in xMoves)
        Check(xGame.TryMove(xGame.CurrentPlayer, pos.ToString(), out _), "Ход в сценарии победы X");
    Check(xGame.Winner == 'X' && xGame.IsFinished, "Не обнаружена линия победы X");
    Check(!xGame.TryMove('O', other[2].ToString(), out _), "Разрешен ход после победы");

    var oGame = new Game();
    // Choose three X cells that do not themselves form a winning line.
    int[] fillers = other.Take(3).ToArray();
    if (winningLines.Any(w => w.All(fillers.Contains)))
        fillers[2] = other[3];
    int[] oMoves = [fillers[0], line[0], fillers[1], line[1], fillers[2], line[2]];
    foreach (int pos in oMoves)
        Check(oGame.TryMove(oGame.CurrentPlayer, pos.ToString(), out _), "Ход в сценарии победы O");
    Check(oGame.Winner == 'O' && oGame.IsFinished, "Не обнаружена линия победы O");
}
var victoryLog = new StringWriter();
new ConsoleGame(new StringReader("1\n4\n2\n5\n3\n"), victoryLog).Run();
Check(victoryLog.ToString().Contains("Победил игрок X!"), "Нет сообщения о победе");

var drawGame = new Game();
foreach (int pos in new[] { 1, 2, 3, 5, 4, 6, 8, 7 })
    Check(drawGame.TryMove(drawGame.CurrentPlayer, pos.ToString(), out _), "Ход до ничьей");
Check(!drawGame.IsFinished, "Ничья до заполнения поля");
Check(drawGame.TryMove('X', "9", out _), "Последний ход ничьей");
Check(drawGame.IsDraw && drawGame.IsFinished && drawGame.Winner == ' ', "Ничья не определена");
Check(!drawGame.TryMove('O', "1", out _), "Разрешен ход после ничьей");
var drawLog = new StringWriter();
new ConsoleGame(new StringReader("1\n2\n3\n5\n4\n6\n8\n7\n9\n"), drawLog).Run();
Check(drawLog.ToString().Contains("Ничья!"), "Нет сообщения о ничьей");
var lastMoveWin = new Game();
foreach (int pos in new[] { 1, 2, 3, 4, 5, 6, 8, 7, 9 })
    Check(lastMoveWin.TryMove(lastMoveWin.CurrentPlayer, pos.ToString(), out _), "Ход до победы на полном поле");
Check(lastMoveWin.Winner == 'X' && !lastMoveWin.IsDraw, "Победа девятым ходом принята за ничью");

foreach (Game finished in new[] { drawGame, lastMoveWin })
{
    finished.Restart();
    Check(Enumerable.Range(1, 9).All(p => finished.GetCell(p) == ' '), "Перезапуск не очистил поле");
    Check(finished.CurrentPlayer == 'X', "После перезапуска ходит не X");
    Check(finished.Winner == ' ' && !finished.IsFinished && !finished.IsDraw, "Итог не сброшен");
    Check(finished.TryMove('X', "1", out _), "Новая партия не принимает ход");
}
var restartLog = new StringWriter();
new ConsoleGame(new StringReader(
    "1\n4\n2\n5\n3\nошибка\nда\n1\n2\n3\n5\n4\n6\n8\n7\n9\nда\n1\n4\n2\n5\n3\nнет\n"), restartLog).Run();
string history = restartLog.ToString();
Check(history.Split("Новая партия.").Length - 1 == 2, "Перезапуск не выполнен дважды");
Check(history.Split("Победил игрок X!").Length - 1 == 2, "Победа после рестарта не обнаружена");
Check(history.Contains("Ничья!"), "Ничья после рестарта не обнаружена");
Check(history.Contains("Введите «да» или «нет»."), "Не проверяется ответ на рестарт");
Check(history.EndsWith("Игра завершена." + Environment.NewLine), "Нет корректного завершения");

long nodes = 0, xWins = 0, oWins = 0, draws = 0;
void Explore(List<int> moves)
{
    nodes++;
    var game = new Game();
    foreach (int pos in moves)
        if (!game.TryMove(game.CurrentPlayer, pos.ToString(), out _))
            throw new Exception("Отклонена допустимая последовательность");
    char[] board = Enumerable.Range(1, 9).Select(game.GetCell).ToArray();
    char expected = ' ';
    // Independent oracle: rows, columns and two diagonals.
    for (int i = 0; i < 3; i++)
    {
        if (board[i * 3] != ' ' && board[i * 3] == board[i * 3 + 1] && board[i * 3] == board[i * 3 + 2])
            expected = board[i * 3];
        if (board[i] != ' ' && board[i] == board[i + 3] && board[i] == board[i + 6])
            expected = board[i];
    }
    if (board[4] != ' ' && ((board[0] == board[4] && board[4] == board[8]) ||
                           (board[2] == board[4] && board[4] == board[6]))) expected = board[4];
    Check(game.Winner == expected, "Ошибка победителя при полном переборе");
    Check(game.IsDraw == (expected == ' ' && moves.Count == 9), "Ошибка ничьей при полном переборе");
    if (game.IsFinished)
    {
        if (game.Winner == 'X') xWins++;
        else if (game.Winner == 'O') oWins++;
        else draws++;
        Check(!game.TryMove(game.CurrentPlayer, "1", out _), "Ход после завершения");
        return;
    }
    Check(game.CurrentPlayer == (moves.Count % 2 == 0 ? 'X' : 'O'), "Ошибка очередности");
    for (int pos = 1; pos <= 9; pos++)
    {
        if (game.GetCell(pos) != ' ') continue;
        moves.Add(pos);
        Explore(moves);
        moves.RemoveAt(moves.Count - 1);
    }
}
Explore([]);
Check(nodes == 549946 && xWins == 131184 && oWins == 77904 && draws == 46080,
    "Неверные итоги полного перебора партий");
Console.WriteLine($"Полный перебор: {nodes} последовательностей, {xWins + oWins + draws} завершенных партий.");
Console.WriteLine($"Победы X: {xWins}; победы O: {oWins}; ничьи: {draws}.");
Console.WriteLine($"Проверок пройдено: {checks}");
