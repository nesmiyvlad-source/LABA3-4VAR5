using System.Collections.Generic;
using System.IO;
using System.Text.Json;

namespace TextQuest;

public class Player
{
    public string Name { get; set; } = "Игрок";
    public int Health { get; set; } = 100;
    public string CurrentLocationId { get; set; } = "forest";
}

public class Location
{
    public string Id { get; set; } = "";
    public string Title { get; set; } = "";
    public string Description { get; set; } = "";
    public Dictionary<string, string> Actions { get; set; } = new();
}

public class GameState
{
    public Player Player { get; set; } = new();
    public Dictionary<string, Location> Locations { get; set; } = new();
}

public static class SaveSystem
{
    private const string FileName = "savegame.json";

    public static void Save(GameState state)
    {
        File.WriteAllText(FileName,
            JsonSerializer.Serialize(state, new JsonSerializerOptions { WriteIndented = true }));
    }

    public static GameState? Load()
    {
        if (!File.Exists(FileName)) return null;
        return JsonSerializer.Deserialize<GameState>(File.ReadAllText(FileName));
    }
}

public class Game
{
    public GameState State { get; private set; } = new();

    public void Init()
    {
        State = SaveSystem.Load() ?? CreateNewGame();
    }

    private GameState CreateNewGame()
    {
        return new GameState
        {
            Player = new Player(),
            Locations = new Dictionary<string, Location>
            {
                {
                    "forest",
                    new Location
                    {
                        Id = "forest",
                        Title = "Лес",
                        Description = "Вы в тёмном лесу. Есть тропа.",
                        Actions = { { "Идти в пещеру", "cave" } }
                    }
                },
                {
                    "cave",
                    new Location
                    {
                        Id = "cave",
                        Title = "Пещера",
                        Description = "Холодная и сырая пещера.",
                        Actions = { { "Вернуться в лес", "forest" } }
                    }
                }
            }
        };
    }

    public Location CurrentLocation => State.Locations[State.Player.CurrentLocationId];

    public void DoAction(string action)
    {
        if (CurrentLocation.Actions.ContainsKey(action))
            State.Player.CurrentLocationId = CurrentLocation.Actions[action];
    }
}

