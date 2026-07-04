namespace Viga.Core.Entities;

public class Team : Entity
{
    public string Name {get; private set;}
    private readonly List<Player> _players = [];
    public IReadOnlyList<Player> Players => _players;  

    public Team(string name)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        
        Name = name;
    }

    public void AddPlayer(Player player)
    {    
        ArgumentNullException.ThrowIfNull(player);
        
    
        if (_players.Contains(player))
        {
            throw new InvalidOperationException("This player is already in team");
        }

        _players.Add(player);
    }

    public void RemovePlayer(Player player)
    {
        ArgumentNullException.ThrowIfNull(player);

        if (!_players.Remove(player))
        {
            throw new InvalidOperationException("Player not found in team");
        }
    }

    public void ChangeName(string newName)
{
    ArgumentException.ThrowIfNullOrWhiteSpace(newName);
    
    Name = newName;
}


public override string ToString()
{
    string playersList = _players.Any() 
        ? string.Join(", ", _players.Select(p => p.ToString())) 
        : "No players";

    return $"Team: {Name}\nPlayers: {playersList}";
}
}