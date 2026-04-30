using System.Security.AccessControl;

namespace Generic_Implementation;

class Program
{
    static void Main(string[] args)
    {
        BattleMap<IHoTep> map = new();
        Elvis theKing = new();
        JFK jfk = new ();
        Mummy bubba = new();

        map.AddCharacter(theKing);
        map.AddCharacter(bubba);
        map.AddCharacter(jfk);

        var currentFighter = map.Inhabitants[0];
        // Console.WriteLine(currentFighter);
        bubba.Move(5, 5).Action(theKing);
        // bubba.Move().Action(jfk);

    }
}
