using System.Reflection.Metadata;
using System.Runtime.CompilerServices;

public class Player
{
    public String HeroName;
    public string RandomNameGenerator()
    {
        string[] names = ["Aragorn", "Anakin", "Optimus Prime"];
        int randomName = Random.Shared.Next(names.Length); 

        HeroName = names[randomName];
        return HeroName;
    }


    int HeroHp = Random.Shared.Next(200, 500);
    int HeroDmg = Random.Shared.Next(20, 50);
}
