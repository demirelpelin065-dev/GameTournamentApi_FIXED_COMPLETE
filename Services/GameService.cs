using GameTournamentApi_FIXED_COMPLETE.Models;
using GameTournamentApi_FIXED_COMPLETE.Services.Interfaces;
using System.Collections.Generic;

namespace GameTournamentApi_FIXED_COMPLETE.Services
{
    public class GameService : IGameService
    {
        private readonly List<Game> _games = new List<Game>
        {
            new Game { Id = 1, Name = "Fortnite", Genre = "Battle Royale" },
            new Game { Id = 2, Name = "Minecraft", Genre = "Sandbox" },
            new Game { Id = 3, Name = "FIFA 23", Genre = "Sports" }
        };

        public List<Game> GetAllGames()
        {
            return _games;
        }
    }
}