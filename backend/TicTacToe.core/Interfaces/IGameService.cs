using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TicTacToe.core.DTO;
using TicTacToe.core.Models;

namespace TicTacToe.core.Interfaces
{
    public interface IGameService
    {
        Game CreateGame(CreateGameRequest request);

        Game GetGame(Guid id);

        Game MakeMove(Guid gameId, MoveRequest request);

        Game Undo(Guid gameId);

        Game ResetGame(Guid gameId);

        Scoreboard GetScoreboard();

        void ResetScoreboard();
    }
}
