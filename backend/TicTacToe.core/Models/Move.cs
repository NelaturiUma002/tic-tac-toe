using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TicTacToe.core.Enums;

namespace TicTacToe.core.Models
{
    public class Move
    {
        public int MoveNumber { get; set; }

        public Player Player { get; set; }

        public int Row { get; set; }

        public int Column { get; set; }
    }
}
