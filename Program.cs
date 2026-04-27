Console.Clear();

Console.WriteLine("--- Soletrar ---\n");

Console.Write("Digite uma palavra: ");
string palavraDigitada = Console.ReadLine()!;

var caracteres = palavraDigitada.ToCharArray();
string palavraSoletrada = String.Join('-', caracteres).ToUpper();

Console.ForegroundColor = (ConsoleColor)14;
Console.WriteLine($"\nSoletrando \"{palavraDigitada.ToUpper()}\": {palavraSoletrada}");
Console.ResetColor();
Console.WriteLine();