namespace Generic_Implementation;

class Program
{
    static void Main(string[] args)
    {
        Elvis elvis = new();
        JFK jfk =new ();
        Mummy mummy = new();

        mummy.Move().Action(elvis);
        mummy.Move().Action(jfk);
    }
}
