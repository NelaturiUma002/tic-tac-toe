using TicTacToe.core.DTO;
using TicTacToe.core.Enums;
using TicTacToe.core.Interfaces;
using TicTacToe.core.Models;
using TicTacToe.core.Repository;
namespace TicTacToe.Core.Services;

public class GameService : IGameService
{
    private readonly InMemoryRepository _repository;

    public GameService(InMemoryRepository repository)
    {
        _repository = repository;
    }

    public Game CreateGame(CreateGameRequest request)
    {
        var game = new Game
        {
            Id = Guid.NewGuid(),
            CurrentPlayer = Player.X,
            Mode = request.Mode,
            Status = GameStatus.InProgress,
            Winner = null,
            ScoreUpdated = false           
        };
        _repository.Games.Add(game.Id, game);

        return game;
    }

    public Game GetGame(Guid id)
    {
        if (!_repository.Games.TryGetValue(id, out var game))
            throw new Exception("Game not found.");

        return game;
    }

    public Game MakeMove(Guid gameId, MoveRequest request)
    {
        var game = GetGame(gameId);

        if (game.Status != GameStatus.InProgress)
            throw new Exception("Game already completed.");

        if (request.Row < 0 || request.Row > 2 ||
            request.Column < 0 || request.Column > 2)
            throw new Exception("Invalid cell.");

        if (!string.IsNullOrEmpty(game.Board[request.Row][request.Column]))
            throw new Exception("Cell already occupied.");

        game.Board[request.Row][request.Column] = game.CurrentPlayer.ToString();

        game.MoveHistory.Add(new Move
        {
            MoveNumber = game.MoveHistory.Count + 1,
            Player = game.CurrentPlayer,
            Row = request.Row,
            Column = request.Column
        });

        CheckWinner(game);

        if (game.Status == GameStatus.InProgress)
            CheckDraw(game);

        if (game.Status == GameStatus.InProgress)
        {
            game.CurrentPlayer =
                game.CurrentPlayer == Player.X
                    ? Player.O
                    : Player.X;
        }

        // Computer Mode
        if (game.Mode == GameMode.Computer &&
            game.Status == GameStatus.InProgress &&
            game.CurrentPlayer == Player.O)
        {
            ComputerMove(game);
        }

        return game;
    }

    public Game Undo(Guid gameId)
    {
        var game = GetGame(gameId);

        if (game.MoveHistory.Count == 0)
            return game;

        // Option A: Disable Undo after completion
        if (game.Status != GameStatus.InProgress)
            throw new Exception("Undo is not allowed after game completion.");

        int movesToUndo = game.Mode == GameMode.Computer ? 2 : 1;

        while (movesToUndo > 0 && game.MoveHistory.Any())
        {
            var lastMove = game.MoveHistory.Last();

            game.Board[lastMove.Row][lastMove.Column] = null;

            game.MoveHistory.RemoveAt(game.MoveHistory.Count - 1);

            game.CurrentPlayer = lastMove.Player;

            movesToUndo--;
        }

        game.Status = GameStatus.InProgress;
        game.Winner = null;
        game.WinningCells.Clear();

        return game;
    }

    public Game ResetGame(Guid gameId)
    {
        var game = GetGame(gameId);

        game.Board = new[]
{
    new string?[3],
    new string?[3],
    new string?[3]
};

        game.MoveHistory.Clear();

        game.Status = GameStatus.InProgress;

        game.Winner = null;

        game.WinningCells.Clear();

        game.CurrentPlayer = Player.X;

        game.ScoreUpdated = false;

        return game;
    }

    private void ComputerMove(Game game)
    {
        // 1. Try to Win
        if (TryStrategicMove(game, Player.O))
            return;

        // 2. Block Human
        if (TryStrategicMove(game, Player.X))
            return;

        // 3. Center

        if (string.IsNullOrEmpty(game.Board[1][1]))
        {
            ExecuteComputerMove(game, 1, 1);
            return;
        }

        // 4. Corners

        int[][] corners =
        {
            new []{0,0},
            new []{0,2},
            new []{2,0},
            new []{2,2}
        };

        foreach (var c in corners)
        {
            if (string.IsNullOrEmpty(game.Board[c[0]][c[1]]))
            {
                ExecuteComputerMove(game, c[0], c[1]);
                return;
            }
        }

        // 5. Any Available Cell

        for (int r = 0; r < 3; r++)
        {
            for (int c = 0; c < 3; c++)
            {
                if (string.IsNullOrEmpty(game.Board[r][c]))
                {
                    ExecuteComputerMove(game, r, c);
                    return;
                }
            }
        }
    }

    private void ExecuteComputerMove(Game game, int row, int column)
    {
        game.Board[row][column] = Player.O.ToString();

        game.MoveHistory.Add(new Move
        {
            MoveNumber = game.MoveHistory.Count + 1,
            Player = Player.O,
            Row = row,
            Column = column
        });

        CheckWinner(game);

        if (game.Status == GameStatus.InProgress)
            CheckDraw(game);

        if (game.Status == GameStatus.InProgress)
            game.CurrentPlayer = Player.X;
    }

    private bool TryStrategicMove(Game game, Player player)
    {
        for (int row = 0; row < 3; row++)
        {
            for (int col = 0; col < 3; col++)
            {
                if (!string.IsNullOrEmpty(game.Board[row][col]))
                    continue;

                game.Board[row][col] = player.ToString();

                bool win = IsWinningBoard(game.Board, player);

                game.Board[row][col] = null;

                if (win)
                {
                    ExecuteComputerMove(game, row, col);
                    return true;
                }
            }
        }

        return false;
    }

    private bool IsWinningBoard(string?[][] board, Player player)
    {
        string p = player.ToString();

        for (int i = 0; i < 3; i++)
        {
            if (board[i][0] == p &&
                board[i][1] == p &&
                board[i][2] == p)
                return true;

            if (board[0][i] == p &&
                board[1][i] == p &&
                board[2][i] == p)
                return true;
        }

        if (board[0][0] == p &&
            board[1][1] == p &&
            board[2][2] == p)
            return true;

        if (board[0][2] == p &&
            board[1][1] == p &&
            board[2][0] == p)
            return true;

        return false;
    }

    public Scoreboard GetScoreboard()
    {
        return _repository.Scoreboard;
    }

    public void ResetScoreboard()
    {
        _repository.Scoreboard.XWins = 0;
        _repository.Scoreboard.OWins = 0;
        _repository.Scoreboard.Draws = 0;
    }

    // ===========================
    // Helper Methods (implemented in next parts)
    // ===========================

    private void CheckWinner(Game game)
    {
        var board = game.Board;

        // Rows
        for (int row = 0; row < 3; row++)
        {
            if (string.IsNullOrEmpty(board[row][0]))
                continue;

            if (board[row][0] == board[row][1] &&
                board[row][1] == board[row][2])
            {
                SetWinner(game, board[row][0]!, new List<CellPosition>
            {
                new() { Row = row, Column = 0 },
                new() { Row = row, Column = 1 },
                new() { Row = row, Column = 2 }
            });

                return;
            }
        }

        // Columns
        for (int col = 0; col < 3; col++)
        {
            if (string.IsNullOrEmpty(board[0][col]))
                continue;

            if (board[0][col] == board[1][col] &&
                board[1][col] == board[2][col])
            {
                SetWinner(game, board[0][col]!, new List<CellPosition>
            {
                new() { Row = 0, Column = col },
                new() { Row = 1, Column = col },
                new() { Row = 2, Column = col }
            });

                return;
            }
        }

        // Main Diagonal
        if (!string.IsNullOrEmpty(board[0][0]) &&
            board[0][0] == board[1][1] &&
            board[1][1] == board[2][2])
        {
            SetWinner(game, board[0][0]!, new List<CellPosition>
        {
            new() { Row = 0, Column = 0 },
            new() { Row = 1, Column = 1 },
            new() { Row = 2, Column = 2 }
        });

            return;
        }

        // Anti Diagonal
        if (!string.IsNullOrEmpty(board[0][2]) &&
            board[0][2] == board[1][1] &&
            board[1][1] == board[2][0])
        {
            SetWinner(game, board[0][2]!, new List<CellPosition>
        {
            new() { Row = 0, Column = 2 },
            new() { Row = 1, Column = 1 },
            new() { Row = 2, Column = 0 }
        });

            return;
        }
    }

    private void SetWinner(Game game, string player, List<CellPosition> winningCells)
    {
        game.Status = GameStatus.Won;

        game.Winner = Enum.Parse<Player>(player);

        game.WinningCells = winningCells;

        UpdateScoreboard(game);
    }

    private void CheckDraw(Game game)
    {
        for (int row = 0; row < 3; row++)
        {
            for (int col = 0; col < 3; col++)
            {
                if (string.IsNullOrEmpty(game.Board[row][col]))
                    return;
            }
        }

        game.Status = GameStatus.Draw;

        UpdateScoreboard(game);
    }

    private void UpdateScoreboard(Game game)
    {
        if (game.ScoreUpdated)
            return;

        if (game.Status == GameStatus.Won)
        {
            if (game.Winner == Player.X)
                _repository.Scoreboard.XWins++;
            else
                _repository.Scoreboard.OWins++;
        }
        else if (game.Status == GameStatus.Draw)
        {
            _repository.Scoreboard.Draws++;
        }

        game.ScoreUpdated = true;
    }
}