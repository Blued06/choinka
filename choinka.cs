Console.Write("podaj liczbe poziomow: ");
int poziomy = int.Parse(Console.ReadLine());

if (poziomy < 3)
{
    Console.WriteLine("za malo poziomow");
    return;
}
if (poziomy > 15)
{
    Console.WriteLine("choinka jest za duza");
    return;
}

Console.WriteLine("    *");
Console.WriteLine("   /\\");
Console.WriteLine("  /  \\");
Console.WriteLine(" /___\\");

for (int i = 0; i < poziomy - 1; i++)
{
    Console.WriteLine(" /    \\");
    Console.WriteLine("/_______\\");
}

if (poziomy >= 6)
{
    Console.WriteLine("   | |");
}
if (poziomy >= 10)
{
    Console.WriteLine("   | |");
}
Console.WriteLine("   | |");
Console.WriteLine("   |_|");
