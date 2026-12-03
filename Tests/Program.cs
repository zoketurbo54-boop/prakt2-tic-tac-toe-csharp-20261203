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

Console.WriteLine($"Проверок пройдено: {checks}");
