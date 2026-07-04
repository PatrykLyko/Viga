namespace Viga.Core.Entities;

public class Player : Entity
{
    public string Name {get;}

    public Player(string name)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        
        Name = name;
    }

    // ToString
    public override string ToString()
    {
        return Name;
    }
}