namespace Generic_Implementation;


public class BattleMap<T> where T : IHoTep
{
    public List<T> Inhabitants { get; } = new();
   
    public const string flameThrower = "Flame Thrower";
    public const string fakeSoul = "Fake Soul";
    public const string soulBottle = "Soul Bottle";

    public void AddCharacter(T character)
    {
        Inhabitants.Add(character);
        Console.WriteLine($"{character.Name} has entered the Battle Map");
    }
}

