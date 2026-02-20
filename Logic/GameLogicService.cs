using System.Collections.Concurrent;

namespace ChallengeSnoop.Logic
{
    public class GameLogicService
    {
        // Guardamos el estado del tablero de cada partida usando el MatchId
        private readonly ConcurrentDictionary<string, GameState> _games = new();

        public void StartGame(string matchId, string player1Id, string player2Id)
        {
            // Inicializamos la partida. Player 1 (el que esperaba) empieza.
            _games[matchId] = new GameState
            {
                PlayerX_Id = player1Id,
                PlayerO_Id = player2Id,
                CurrentTurnId = player1Id // Empieza la X
            };
        }

        public PlayResult ProcessMove(string matchId, string userId, int row, int col)
        {
            var result = new PlayResult { IsValid = false };

            // Verificamos que la partida exista
            if (!_games.TryGetValue(matchId, out var game)) return result;

            // Verificamos que sea el turno de quien envió la jugada
            if (game.CurrentTurnId != userId) return result;

            // Verificamos que la celda esté vacía ('\0' es el valor por defecto de char)
            if (game.Board[row, col] != '\0') return result;

            // Asignamos 'X' o 'O' dependiendo de quién es el jugador
            char symbol = userId == game.PlayerX_Id ? 'X' : 'O';
            game.Board[row, col] = symbol;
            game.MovesCount++;
            result.IsValid = true;

            // Validamos si con este movimiento ganó
            if (CheckWinner(game.Board, symbol))
            {
                result.IsGameOver = true;
                result.WinnerId = userId;
                result.Player1Id = game.PlayerX_Id; // Para guardado en BD
                result.Player2Id = game.PlayerO_Id; // Para guardado en BD
            }
            // Validamos empate (tablero lleno y nadie ganó)
            else if (game.MovesCount >= 9)
            {
                result.IsGameOver = true;
                result.IsDraw = true;
                result.Player1Id = game.PlayerX_Id;
                result.Player2Id = game.PlayerO_Id;
            }
            else
            {
                // Si sigue el juego, cambiamos el turno al oponente
                game.CurrentTurnId = userId == game.PlayerX_Id ? game.PlayerO_Id : game.PlayerX_Id;
            }

            return result;
        }

        public void EndGame(string matchId)
        {
            // Limpiamos la memoria cuando termina la partida
            _games.TryRemove(matchId, out _);
        }

        // Lógica clásica de Ta-Te-Ti para buscar 3 en línea
        private bool CheckWinner(char[,] board, char symbol)
        {
            // Filas y Columnas
            for (int i = 0; i < 3; i++)
            {
                if ((board[i, 0] == symbol && board[i, 1] == symbol && board[i, 2] == symbol) ||
                    (board[0, i] == symbol && board[1, i] == symbol && board[2, i] == symbol))
                    return true;
            }
            // Diagonales
            if ((board[0, 0] == symbol && board[1, 1] == symbol && board[2, 2] == symbol) ||
                (board[0, 2] == symbol && board[1, 1] == symbol && board[2, 0] == symbol))
                return true;

            return false;
        }
    }

    // Clases auxiliares para el estado
    public class GameState
    {
        public char[,] Board { get; set; } = new char[3, 3];
        public string PlayerX_Id { get; set; } = string.Empty;
        public string PlayerO_Id { get; set; } = string.Empty;
        public string CurrentTurnId { get; set; } = string.Empty;
        public int MovesCount { get; set; } = 0;
    }

    public class PlayResult
    {
        public bool IsValid { get; set; }
        public bool IsGameOver { get; set; }
        public bool IsDraw { get; set; }
        public string? WinnerId { get; set; }

        // Propiedades extra para facilitar el guardado en base de datos
        public string Player1Id { get; set; } = string.Empty;
        public string Player2Id { get; set; } = string.Empty;
    }
}