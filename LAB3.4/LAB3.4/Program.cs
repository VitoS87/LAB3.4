Console.WriteLine("------------------------------");
Console.WriteLine("|       x       |       y     |");
Console.WriteLine("------------------------------");
for (double x = 0.2; x <= 2.2; x += 0.2)
{
    Console.WriteLine($"|{x,9:F2}{"",6}|{((1.8 * Math.Pow(x,2))-Math.Sin(10*x)),10:F2}{"",3}|");
}
Console.WriteLine("------------------------------");