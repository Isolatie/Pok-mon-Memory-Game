using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using MemoryGameLogic;

namespace MemoryGame
{
    public partial class Form1 : Form
    {
        private Game game;                      // Reference to the Game object
        private List<PictureBox> pictureBoxes;   // List to store all the PictureBoxes (cards)
        private List<Card> flippedCards;         // List to track flipped cards in a round
        private Timer gameTimer;                // Timer to track player's turn time
        private int currentPlayerTime;          // Remaining time for the current player

        private Label LabelTimer;
        private Label Player1Score;
        private Label Player2Score;

        private Label Player1Name;  
        private Label Player2Name;  

        private string player1Name = "Player1";  // Default Player1 name
        private string player2Name = "Player2";  // Default Player2 name
        private bool player1Set = false;  // Check if Player1 name is set
        private bool player2Set = false;  // Check if Player2 name is set

        private bool gameStarted = false;


        public Form1()
        {
            InitializeComponent();

            // Initialize timer
            gameTimer = new Timer();
            gameTimer.Interval = 1000;  // 1-second interval
            gameTimer.Tick += TimerTick; // GPT

            LabelTimer = label1;
            Player1Score = Score1;  
            Player2Score = Score2;

            Player1Name = Player1Text; 
            Player2Name = Player2Text;

            // Disable the Start button until both player names are set
            StartButton.Enabled = false;

            // Initialize the game when the form loads
            StartNewGame();
        }

        private void StartNewGame()
        {

            // Create a new board with the list of image paths
            List<string> cardImages = GetCardImagePaths();
            Board board = new Board(cardImages);

            // Initialize the game
            game = new Game(player1Name, player2Name, board);

            game.GameEnded += ShowEndGameResults; // GPT

            // Initialize the UI picture boxes
            InitializePictureBoxes();

            // Initialize flippedCards list to track two flipped cards at a time
            flippedCards = new List<Card>();

            // Set the player's time and start the timer
            currentPlayerTime = 10;

        }

        // Menu item click event to input name for player1
        private void player1MenuItem_Click(object sender, EventArgs e)
        {
            Form2 playerNameForm = new Form2();
            if (playerNameForm.ShowDialog() == DialogResult.OK)
            {
                player1Name = playerNameForm.PlayerName; // Get player1's name from Form2
                player1Set = true;

                Player1Text.Text = player1Name;

                CheckStartButton();
            }
        }

        // Menu item click event to input name for player2
        private void player2MenuItem_Click(object sender, EventArgs e)
        {
            Form2 playerNameForm = new Form2();
            if (playerNameForm.ShowDialog() == DialogResult.OK)
            {
                player2Name = playerNameForm.PlayerName;
                player2Set = true;

                Player2Text.Text = player2Name;

                CheckStartButton();
            }
        }

        private void CheckStartButton()
        {
            if (player1Set && player2Set)
            {
                StartButton.Enabled = true;
            }
        }

        // Start button click event to start the game
        private void StartButton_Click(object sender, EventArgs e)
        {
            StartButton.Visible = false; // Hide the Start button
            gameStarted = true;          
            gameTimer.Start();           // Start the game timer
            MessageBox.Show($"{player1Name} vs {player2Name}");
        }


        private List<string> GetCardImagePaths() // GPT
        {
            return new List<string> { "Resources/bulbasaur1.png", "Resources/charmander.png", "Resources/chikorita.png", "Resources/cyndaquill.png", "Resources/mudkip.png", "Resources/pikachu.png", "Resources/squirtle.png", "Resources/torchic.png", "Resources/totodile.png", "Resources/treecko.png" };
        }

        // Initialize the PictureBoxes (UI cards) based on the game board
        private void InitializePictureBoxes()
        {
            pictureBoxes = new List<PictureBox> // GPT
            {
                pictureBox4, pictureBox5, pictureBox6, pictureBox7, pictureBox8, pictureBox9, pictureBox10,
                pictureBox11, pictureBox12, pictureBox13, pictureBox14, pictureBox15, pictureBox16, pictureBox17,
                pictureBox18, pictureBox19, pictureBox20, pictureBox21, pictureBox22, pictureBox23
            };

            // Set each PictureBox's Tag to the corresponding Card object from the board
            for (int i = 0; i < pictureBoxes.Count; i++)
            {
                pictureBoxes[i].Tag = game.GameBoard.Cards[i];  // Associate each PictureBox with a Card
                pictureBoxes[i].Click += The_Click_Event;       // Attach the click event handler
            }
        }

        // Event handler for card clicks
        private void The_Click_Event(object sender, EventArgs e)
        {
            // Prevent card interactions if the game hasn't started
            if (!gameStarted)
            {
                MessageBox.Show("Please press the 'Start' button to begin the game.");
                return;
            }

            // Find the clicked card (linked via the PictureBox Tag property)
            PictureBox clickedPictureBox = (PictureBox)sender;
            Card clickedCard = (Card)clickedPictureBox.Tag;

            // If the card is already flipped or matched, ignore the click
            if (clickedCard.IsFlipped || clickedCard.IsMatched || flippedCards.Count >= 2)
                return;

            // Flip the card
            clickedCard.Flip();
            UpdateCardUI(clickedPictureBox, clickedCard);  // Update the card's appearance in the UI

            // Track the flipped card
            flippedCards.Add(clickedCard);

            // Allow only two cards to be flipped per turn
            if (flippedCards.Count == 2)
            {
                // Disable all cards while checking match
                DisableAllCards();

                // Check if the two flipped cards are a match
                if (game.CheckMatch(flippedCards[0], flippedCards[1]))
                {
                    UpdateScores(); // Update the score display

                    if (game.AreAllCardsMatched()) // Check if all cards have been matched (flipped)
                    {
                        // Call the EndGame method from the Game Class
                        game.EndGame();
                    
                        return; // Exit the method to prevent further processing
                    }


                    // Reset flippedCards list for next turn
                    flippedCards.Clear();
                    EnableAllCards(); // Re-enable all cards that weren't matched before for another turn

                }
                else
                {   // GPT
                    // Cards didn't match: flip them back after a short delay
                    Timer delayTimer = new Timer();
                    delayTimer.Interval = 1000;  // 1 second delay
                    delayTimer.Tick += (s, ev) =>
                    {
                        delayTimer.Stop();

                        // Flip back the unmatched cards
                        flippedCards[0].Flip();
                        flippedCards[1].Flip();

                        // Update UI for both cards
                        UpdateCardUI(pictureBoxes[game.GameBoard.Cards.IndexOf(flippedCards[0])], flippedCards[0]);
                        UpdateCardUI(pictureBoxes[game.GameBoard.Cards.IndexOf(flippedCards[1])], flippedCards[1]);

                        // Clear flipped cards and re-enable cards for the next player's turn
                        flippedCards.Clear();
                        EnableAllCards();

                        // Switch to the next player's turn
                        game.SwitchTurn();
                        UpdatePlayerTurnUI();
                        ResetTimerForNewTurn(); // Restart the timer for the new player's turn
                    };
                    delayTimer.Start();
                }
            }
        }

        private void DisableAllCards()
        {
            foreach (var pictureBox in pictureBoxes)
            {
                pictureBox.Enabled = false;  // Disable each card (PictureBox)
            }
        }

        private void EnableAllCards()
        {
            foreach (var pictureBox in pictureBoxes)
            {
                Card card = (Card)pictureBox.Tag;

                // Only re-enable cards that are not matched
                if (!card.IsMatched)
                {
                    pictureBox.Enabled = true;
                }
            }
        }

        private void UpdateScores()
        {
            Player1Score.Text = $"{game.Player1.Score}"; // Update the score of Player1
            Player2Score.Text = $"{game.Player2.Score}";
        }

        // Method to update the PictureBox UI to reflect the card state (flipped or not)
        private void UpdateCardUI(PictureBox pictureBox, Card card)
        {
            if (card.IsFlipped)
            {
                pictureBox.Image = Image.FromFile(card.ImagePath);
            }
            else
            {
                pictureBox.Image = Image.FromFile("Resources/pokemoncard.png");
            }
        }

        private void ResetTimerForNewTurn()
        {
            currentPlayerTime = 10;  // Set the time limit for each player (e.g., 10 seconds)
            LabelTimer.Text = $"{currentPlayerTime}";  // Update the timer label
            gameTimer.Start();  // Restart the timer for the next turn
        }

        // Timer event to handle countdown for the current player's turn
        private void TimerTick(object sender, EventArgs e) // GPT
        {
            if (currentPlayerTime > 0)
            {
                currentPlayerTime--;
                LabelTimer.Text = $"{currentPlayerTime}"; // Update the timer label
            }
            else
            {
                gameTimer.Stop();
                MessageBox.Show($"Time's up! {game.CurrentPlayer.Name}'s turn is over.");

                if (flippedCards.Count == 1)
                {
                    flippedCards[0].Flip(); // Flip the card back
                    UpdateCardUI(pictureBoxes[game.GameBoard.Cards.IndexOf(flippedCards[0])], flippedCards[0]); // Update UI
                    flippedCards.Clear(); // Clear the flippedCards list
                }

                // Switch to the next player's turn
                game.SwitchTurn();
                UpdatePlayerTurnUI();
                currentPlayerTime = 10;  // Reset for the next player
                ResetTimerForNewTurn();
            }
        }
        
        private void UpdatePlayerTurnUI() // GPT
        {
            // Reset both players' TextBox backgrounds
            Player1Name.BackColor = SystemColors.Control; // Default color
            Player2Name.BackColor = SystemColors.Control; 

            // Highlight the current player's TextBox
            if (game.CurrentPlayer == game.Player1)
            {
                Player1Name.BackColor = Color.LightGreen; // Highlight color for Player1
            }
            else
            {
                Player2Name.BackColor = Color.LightGreen;
            }
        }
        public void ShowEndGameResults(string resultMessage)
        {
            MessageBox.Show(resultMessage, "Game Over", MessageBoxButtons.OK, MessageBoxIcon.Information);
            Application.Restart(); // GPT
        }
    }
}






