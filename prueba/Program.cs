double [,] matris = new double[3, 3];

Console.WriteLine("Matrices");
Console.WriteLine("ingrese las temperaturas");
int cont = 1;
for(int f = 0; f < 3; f++)
try
{
    for(int c = 0; c < 3; c++)
    {
        Console.WriteLine("dime la temperatura de dia #" + (c+1));
        matris[f, c] = Convert.ToDouble(Console.ReadLine()!);
    }
}
catch (FormatException ex)
{
    Console.WriteLine("Error ingrese un número válido: " + ex.Message);
    f--;
}

Console.Clear();
Console.WriteLine("temperaturas registradas");
for (int f = 0; f < 3; f++)
{
    for (int c = 0; c < 3; c++)
    {
        if (matris[f, c] >= 40) Console.ForegroundColor = ConsoleColor.Red;
            else if (matris[f, c] >= 35) Console.ForegroundColor = ConsoleColor.Yellow;
            else Console.ForegroundColor = ConsoleColor.Green;
        Console.Write($" {matris[f, c]} "  );
    }
    Console.WriteLine();
    Console.ResetColor();
}