using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MemoryGameLogic
{
    public class Card
    {
        public string ImagePath { get; private set; }  // The path to the image
        public bool IsFlipped { get; private set; }    // Tracks whether the card is flipped
        public bool IsMatched { get; private set; }    // Tracks whether the card is matched

        public Card(string imagePath)
        {
            ImagePath = imagePath;
            IsFlipped = false;
            IsMatched = false;
        }

        public void Flip()
        {
            IsFlipped = !IsFlipped; // Set card to IsFlipped
        }

        public void SetMatched()
        {
            IsMatched = true; // Set card to IsMatched
        }
    }

}
