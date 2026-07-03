namespace Viga.Core.Entities;

public class Player
{
    Guid Id {get;}
    public string Name {get;}

    public Player(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new ArgumentException(
                "Player name cannot be empty.",
                nameof(name));
        }
        
        Id = Guid.NewGuid();
        Name = name;
    }
}