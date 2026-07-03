using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TicTacToe.core.Enums;

namespace TicTacToe.core.Models
{
    public class Game
    {
        public Guid Id { get; set; }

        public string?[][] Board { get; set; } = new[]
            {
                new string?[3],
                new string?[3],
                new string?[3]
            };

        public Player CurrentPlayer { get; set; } = Player.X;

        public GameMode Mode { get; set; }

        public GameStatus Status { get; set; } = GameStatus.InProgress;

        public Player? Winner { get; set; }

        public List<Move> MoveHistory { get; set; } = new();

        public List<CellPosition> WinningCells { get; set; } = new();

        public bool ScoreUpdated { get; set; } = false;
    }
}
