using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;

namespace TextQuest
{
    public class Player
    {
        public string Name { get; set; }
        public int Health { get; set; }
        public string CurrentLocationId { get; set; }
        public List<string> Inventory { get; set; } = new List<string>();
    }

    public class Location
    {
        public string Id { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public Dictionary<string, string> Actions { get; set; }
            = new Dictionary<string, string>();
    }

    public class GameState
    {
        public Player Player { get; set; }
        public Dictionary<string, Location> Locations { get; set; }
    }

    public static class SaveSystem
    {
        private const string FileName = "savegame.json";

        public static void Save(GameState state)
        {
            string json = JsonSerializer.Serialize(state, new JsonSerializerOptions
            {
                WriteIndented = true
            });
            File.WriteAllText(FileName, json);
        }

        public static GameState Load()
        {
            if (!File.Exists(FileName))
                return null;

            string json = File.ReadAllText(FileName);
            return JsonSerializer.Deserialize<GameState>(json);
        }
    }

    public class Game
    {
        private GameState state;

        public void Start()
        {
            state = SaveSystem.Load();
            if (state == null)
                NewGame();
            else
                Console.WriteLine("Загружено сохранение.\n");

            Loop();
        }

        private void NewGame()
        {
            Console.Write("Имя героя: ");
            string name = Console.ReadLine();

            state = new GameState
            {
                Player = new Player
                {
                    Name = name,
                    Health = 100,
                    CurrentLocationId = "forest"
                },
                Locations = new Dictionary<string, Location>
                {
                    {
                        "forest",
                        new Location
                        {
                            Id = "forest",
                            Title = "Лес",
                            Description = "Темный лес. Есть тропа.",
                            Actions = new Dictionary<string, string>
                            {
                                { "идти", "cave" }
                            }
                        }
                    },
                    {
                        "cave",
                        new Location
                        {
                            Id = "cave",
                            Title = "Пещера",
                            Description = "Холодная пещера.",
                            Actions = new Dictionary<string, string>
                            {
                                { "назад", "forest" }
                            }
                        }
                    }
                }
            };
        }

        private void Loop()
        {
            while (true)
            {
                var loc = state.Locations[state.Player.CurrentLocationId];

                Console.WriteLine($"\n== {loc.Title} ==");
                Console.WriteLine(loc.Description);

                foreach (var a in loc.Actions.Keys)
                    Console.WriteLine($"- {a}");

                Console.WriteLine("- сохранить");
                Console.WriteLine("- выход");

                Console.Write("> ");
                string cmd = Console.ReadLine().ToLower();

                if (cmd == "выход")
                {
                    SaveSystem.Save(state);
                    return;
                }

                if (cmd == "сохранить")
                {
                    SaveSystem.Save(state);
                    Console.WriteLine("Сохранено.");
                    continue;
                }

                if (loc.Actions.ContainsKey(cmd))
                    state.Player.CurrentLocationId = loc.Actions[cmd];
                else
                    Console.WriteLine("Неизвестная команда.");
            }
        }
    }

    class Program
    {
        static void Main()
        {
            new Game().Start();
        }
    }
}


