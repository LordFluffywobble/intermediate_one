using System.Runtime;

namespace Generic_Implementation;


public interface IHoTep
{
    (int X, int Y) Position { get; set; }
    string Name { get; }
    IHoTep Move(int X, int Y);
    IHoTep Action(IHoTep target);

}

public class Elvis : IHoTep
{
    public string Name => "Elvis'";
    public (int X, int Y) Position { get; set; } = (0, 0);
    public IHoTep Move(int X, int Y)
    {
        Console.WriteLine($"{Name} moves ");
        return this;
    }
    public IHoTep Action(IHoTep target)
    {
        return this;
    }
}

    public class JFK : IHoTep
    {
        public string Name => "JFK's";
       public (int X, int Y) Position { get; set; } = (0, 0);

        public IHoTep Move(int X, int Y)
        {
           return this;
        }

        public IHoTep Action(IHoTep target)
        {
           return this;
        }
    }

    public class Mummy : IHoTep
    {
        public string Name => "Mummy";
        public (int X, int Y) Position { get; set; } = (5, 10);
        

        public IHoTep Move(int X, int Y)
        {
            Console.Write($"{Name} moves to ");
            return this;
        }
            

        public IHoTep Action(IHoTep target)
        {
             Console.WriteLine($"Suck {target.Name} soul");
             return this;
        }
    }

//"Pharaoh gobbles donkey goobers"
//"Cleopatra does the nasty"
