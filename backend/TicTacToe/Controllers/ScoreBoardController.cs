using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using TicTacToe.core.Interfaces;

namespace TicTacToe.api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ScoreBoardController : ControllerBase
    {
        private readonly IGameService _gameService;

        public ScoreBoardController(IGameService gameService)
        {
            _gameService = gameService;
        }

        [HttpGet]
        public IActionResult GetScoreboard()
        {
            return Ok(_gameService.GetScoreboard());
        }

        [HttpPost("reset")]
        public IActionResult ResetScoreboard()
        {
            _gameService.ResetScoreboard();

            return Ok(new
            {
                Message = "Scoreboard reset successfully."
            });
        }
    }
}
