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


    public int EnemyHp = Random.Shared.Next(200, 500);
    public int EnemyDmg;
}
