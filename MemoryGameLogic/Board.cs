using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Collections.Generic;

namespace MemoryGameLogic
{
    public class Board
    {
        public List<Card> Cards { get; private set; }

        public Board(List<string> cardImages)
        {

            // Duplicate the images to create pairs and shuffle them
            List<string> allCardImages = cardImages.Concat(cardImages).ToList();
            Shuffle(allCardImages);  // Shuffle the card images

            // Create cards based on the shuffled images
            Cards = new List<Card>();
            foreach (string imagePath in allCardImages)
            {
                Cards.Add(new Card(imagePath));
            }
        }

        // Shuffle algorithm to randomize the card list
        private void Shuffle(List<string> list)
        {
            Random rng = new Random();
            int n = list.Count;
            while (n > 1)
            {
                n--;
                int k = rng.Next(n + 1); 
                string value = list[k];
                list[k] = list[n];
                list[n] = value;
            }
        }
    }
}
