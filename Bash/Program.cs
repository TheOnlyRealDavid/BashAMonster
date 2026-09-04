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

while(P.HeroHp > 0 && E.EnemyHp > 0)
{
    Console.WriteLine($"{P.HeroName}: {P.HeroHp} Health");
    E.EnemyDmg = Random.Shared.Next(20, 50);
    P.HeroHp -= E.EnemyDmg;
    Console.WriteLine($"{E.EnemyName} did {E.EnemyDmg}");

    Console.WriteLine($"{E.EnemyName}: {E.EnemyHp} Health");
    P.HeroDmg = Random.Shared.Next(20, 50);
    E.EnemyHp -= P.HeroDmg;
    Console.WriteLine($"{P.HeroName} did {P.HeroDmg}");

    Console.ReadLine();
    Console.Clear();
}

if(P.HeroHp < 0)
{
    Console.WriteLine($"{E.EnemyName} won the fight");
    Console.ReadLine();

}

else if(E.EnemyHp < 0)
{
    Console.WriteLine($"{P.HeroName} won the fight");
    Console.ReadLine();
}