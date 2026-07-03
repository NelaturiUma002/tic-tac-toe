using TicTacToe.core.Models;

namespace TicTacToe.core.Repository
{
    public class InMemoryRepository
    {
        public Dictionary<Guid, Game> Games { get; } = new();

        public Scoreboard Scoreboard { get; } = new();
    }
}
