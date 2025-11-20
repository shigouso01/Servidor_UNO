using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UNO_Server.Game
{
    public class Deck
    {
        private readonly Random rng = new();
        public List<Card> Cards { get; } = new();

        public Deck()
        {
            InitDeck();
            Shuffle();
        }

        private void InitDeck()
        {
            var colors = new[] { CardColor.Red, CardColor.Green, CardColor.Blue, CardColor.Yellow };

            foreach (var color in colors)
            {
                for (int i = 0; i < 10; i++)
                {
                    Cards.Add(new Card { Color = color, Type = CardType.Number, Number = i });
                }

                Cards.Add(new Card { Color = color, Type = CardType.Skip });
                Cards.Add(new Card { Color = color, Type = CardType.Reverse });
                Cards.Add(new Card { Color = color, Type = CardType.DrawTwo });
            }

            for (int i = 0; i < 4; i++)
            {
                Cards.Add(new Card { Color = CardColor.Wild, Type = CardType.Wild });
                Cards.Add(new Card { Color = CardColor.Wild, Type = CardType.WildDrawFour });
            }
        }

        private void Shuffle() =>
            Cards.Sort((a, b) => rng.Next(-1, 2));

        public Card Draw()
        {
            var card = Cards[0];
            Cards.RemoveAt(0);
            return card;
        }
    }
}
