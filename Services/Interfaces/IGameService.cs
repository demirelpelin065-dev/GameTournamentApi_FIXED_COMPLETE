using GameTournamentApi_FIXED_COMPLETE.Models;
using System.Collections.Generic;

namespace GameTournamentApi_FIXED_COMPLETE.Services.Interfaces
{
    public interface IGameService
    {
        List<Game> GetAllGames();
    }
}