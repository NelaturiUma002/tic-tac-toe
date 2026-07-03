using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using TicTacToe.core.DTO;
using TicTacToe.core.Interfaces;

namespace TicTacToe.api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class GamesController : ControllerBase
    {
        private readonly IGameService _gameService;

        public GamesController(IGameService gameService)
        {
            _gameService = gameService;
        }

        /// <summary>
        /// Create a new game
        /// </summary>
        [HttpPost]
        public IActionResult CreateGame(CreateGameRequest request)
        {
            try
            {
                var game = _gameService.CreateGame(request);

                return CreatedAtAction(
                    nameof(GetGame),
                    new { id = game.Id },
                    game);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        /// <summary>
        /// Get current game
        /// </summary>
        [HttpGet("{id:guid}")]
        public IActionResult GetGame(Guid id)
        {
            try
            {
                return Ok(_gameService.GetGame(id));
            }
            catch (Exception ex)
            {
                return NotFound(ex.Message);
            }
        }

        /// <summary>
        /// Make a move
        /// </summary>
        [HttpPost("{id:guid}/moves")]
        public IActionResult MakeMove(Guid id, MoveRequest request)
        {
            try
            {
                return Ok(_gameService.MakeMove(id, request));
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        /// <summary>
        /// Undo last move
        /// </summary>
        [HttpPost("{id:guid}/undo")]
        public IActionResult Undo(Guid id)
        {
            try
            {
                return Ok(_gameService.Undo(id));
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        /// <summary>
        /// Reset game
        /// </summary>
        [HttpPost("{id:guid}/reset")]
        public IActionResult Reset(Guid id)
        {
            try
            {
                return Ok(_gameService.ResetGame(id));
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}
