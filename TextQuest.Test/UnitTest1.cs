using System.Collections.Generic;
using System.IO;
using Xunit;
using TextQuest;

public class SaveSystemTests
{
    [Fact]
    public void SaveAndLoad_GameState_ShouldBeEqual()
    {
    
        var state = new GameState
        {
            Player = new Player
            {
                Name = "Test",
                Health = 100,
                CurrentLocationId = "forest"
            },
            Locations = new Dictionary<string, Location>()
        };

    
        SaveSystem.Save(state);
        var loaded = SaveSystem.Load();

      
        Assert.NotNull(loaded);
        Assert.Equal("Test", loaded.Player.Name);
        Assert.Equal(100, loaded.Player.Health);
        Assert.Equal("forest", loaded.Player.CurrentLocationId);


        File.Delete("savegame.json");
    }
}

