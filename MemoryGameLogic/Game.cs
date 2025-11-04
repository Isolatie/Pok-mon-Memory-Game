using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Timers;

namespace MemoryGameLogic
{
    public class Game
    {
        public Player Player1 { get; set; }
        public Player Player2 { get; set; }
        public Player CurrentPlayer { get; set; }
        public Board GameBoard { get; set; }
        public bool GameOver { get; set; }
        public int CurrentPlayerTime { get; set; }  // Remaining time for current player
        
        public event Action<string> GameEnded; // Event to notify when the game ends


        public Game(string player1Name, string player2Name, Board board)
        {
            Player1 = new Player(player1Name);
            Player2 = new Player(player2Name);
            CurrentPlayer = Player1;  // Player 1 starts first
            GameBoard = board;
            GameOver = false;
        }

        // Switch turns between players and reset time for the new player
        public void SwitchTurn()
        {
            if (CurrentPlayer == Player1)
            {
                CurrentPlayer = Player2;
            }
            else
            {
                CurrentPlayer = Player1;
            }
            CurrentPlayerTime = CurrentPlayerTime;  // Reset the time for the new player
        }


        public bool CheckMatch(Card card1, Card card2)
        {
            if (card1.ImagePath == card2.ImagePath)
            {
                card1.SetMatched();
                card2.SetMatched();
                CurrentPlayer.AddScore(1);
                return true;
            }
            return false;
        }

        // End the game, stop the timer, and decide the winner
        public void EndGame()
        {
            GameOver = true;

            // Determine the winner based on the score
            string resultMessage;
            if (Player1.Score > Player2.Score)
            {
                resultMessage = $"{Player1.Name} wins with {Player1.Score} points!";
            }
            else if (Player2.Score > Player1.Score)
            {
                resultMessage = $"{Player2.Name} wins with {Player2.Score} points!";
            }
            else
            {
                resultMessage = "It's a tie!";
            }

            // Trigger the GameEnded event
            GameEnded?.Invoke(resultMessage); // GPT
        }

        public bool AreAllCardsMatched()
        {
            return GameBoard.Cards.All(card => card.IsMatched);
        }

    }

}
