using System;

namespace Bash;

public class Enemy
{
    public String EnemyName;
    public string RandomNameGenerator()
    {
        string[] names = ["Sauron", "Palpatine", "Megatron"];
        int randomName = Random.Shared.Next(names.Length); 

        EnemyName = names[randomName];
        return EnemyName;
    }


    int EnemyHp = Random.Shared.Next(200, 500);
    int EnemyDmg = Random.Shared.Next(20, 50);
}
