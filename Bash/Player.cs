public class Player
{

    string[] names = ["Aragorn", "Anakin", "Optimus Prime"];
    int randomName = Random.Shared.Next(names.Length);
    Console.WriteLine($"{names[randomName]}");
    int Hp = Random.Shared.Next(200, 500);
    int Dmg = Random.Shared.Next(20, 50);
}
