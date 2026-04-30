using System.Runtime;

namespace Generic_Implementation;


public interface IHoTep
{
    int[,] Position { get; }
    string Name { get; }
    IHoTep Move();
    IHoTep Action(IHoTep target);

}

public class Elvis : IHoTep
{
    public string Name => "Elvis'";
    public int[,] Position => new int[,] {{0, 0}};
    public IHoTep Move()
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
        public int[,] Position => new int[,] {{0, 0}};
        public IHoTep Move()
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
        public int[,] Position => new int[,] {{0, 0}};

        public IHoTep Move()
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


