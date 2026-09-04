using System.Security.Cryptography.X509Certificates;
using Bash;

Player P = new Player();
Enemy E = new Enemy();

E.RandomNameGenerator();

Console.WriteLine("Welcome to Bash A Monster, (press enter to continue)");
Console.ReadLine();
Console.Clear();

Console.WriteLine("Do you want to name your hero yourself?");
Console.WriteLine("Yes");
Console.WriteLine("No");
string NameHero = Console.ReadLine();
Console.ReadLine();
Console.Clear();

while(NameHero != "Yes" && NameHero != "No")
{
    Console.WriteLine("Do you want to name your Hero yourself?");
    Console.WriteLine("Yes");
    Console.WriteLine("No");
    NameHero = Console.ReadLine();
    Console.ReadLine();
    Console.Clear();
}

if(NameHero == "Yes")
{
    Console.WriteLine("What do you name your Hero?");
    P.HeroName = Console.ReadLine();

    Console.WriteLine($"Your Hero is named {P.HeroName}");
    Console.ReadLine();
    Console.Clear();
}

else if(NameHero == "No")
{
    P.RandomNameGenerator();
    Console.WriteLine($"Your Heros name is {P.HeroName}");
    Console.ReadLine();
    Console.Clear();
}