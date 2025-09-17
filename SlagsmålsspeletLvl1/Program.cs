
int hpleft = 100;
int hpright = 100;

int i = Random.Shared.Next(11);

Console.WriteLine("Press ENTER to start");
Console.ReadLine();

while (hpleft > 1 && hpright > 1)
{
    hpright -= i;
    Console.WriteLine($"CHAMPION dealt {i} damage to OPPONENT \nOPONENT has {hpright} HP left");
    Console.WriteLine("-----------------------------------------");

    i = Random.Shared.Next(11);

    hpleft -= i;
    Console.WriteLine($"OPPONENT dealt {i} damage to CHAMPION \nCHAMPION has {hpleft} HP left");
    Console.WriteLine("-----------------------------------------");

    i = Random.Shared.Next(11);

    Console.ReadKey();
    Console.Clear();
}


if (hpleft < 1 && hpright < 1)
{
    Console.WriteLine("The fighters knocked eacother out");
}
else
{
    if (hpleft < 1)
    {
        Console.WriteLine("OPPONENT wins");
    }
    if (hpright < 1)
    {
        Console.WriteLine("CHAMPION wins");
    }
}

Console.WriteLine("Press ENTER to quit");
Console.ReadLine();