using Spectre.Console;

AnsiConsole.MarkupLine("[green]Hello, World![/]");

int total = 0;
for (int i = 0; i <= 5; i++)
{
  total += i;
  Console.WriteLine($"i = {i}, total = {total}");
}

Console.Write("Type a number: ");
string? input = Console.ReadLine();
Console.WriteLine($"You typed: {input}");
