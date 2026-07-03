using TicTacToe.core.Enums;
using TicTacToe.core.Models;

namespace TicTacToe.core.DTO
{
    public class GameResponse
    {
        public Guid Id { get; set; }

        public string[,] Board { get; set; }

        public Player CurrentPlayer { get; set; }

        public GameMode Mode { get; set; }

        public GameStatus Status { get; set; }

        public Player? Winner { get; set; }

        public List<CellPosition> WinningCells { get; set; }

        public List<Move> MoveHistory { get; set; }
    }
}
