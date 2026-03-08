using Microsoft.AspNetCore.Mvc;
using GameTournamentApi_FIXED_COMPLETE.Services.Interfaces;

namespace GameTournamentApi_FIXED_COMPLETE.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class GamesController : ControllerBase
    {
        private readonly IGameService _gameService;

        public GamesController(IGameService gameService)
        {
            _gameService = gameService;
        }

        [HttpGet]
        public IActionResult GetGames()
        {
            var games = _gameService.GetAllGames();
            return Ok(games);
        }

        [HttpGet("/")]
        public IActionResult Root()
        {
            return Ok("Servern är igång!");
        }
    }
}