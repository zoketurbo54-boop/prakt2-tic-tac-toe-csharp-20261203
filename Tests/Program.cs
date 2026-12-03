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

Console.WriteLine($"Проверок пройдено: {checks}");
