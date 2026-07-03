namespace Viga.Core.Entities;

public class Team
{
    public Guid Id {get;}
    public string Name {get;}
    private List<Player> _players = [];
    public IReadOnlyList<Player> Players => _players;  

    public Team(string name)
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

    public void AddPlayer(Player player)
    {   
        _players.Add(player);
    }
}