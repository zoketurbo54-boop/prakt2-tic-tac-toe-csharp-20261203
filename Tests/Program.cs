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

Console.WriteLine($"Проверок пройдено: {checks}");
