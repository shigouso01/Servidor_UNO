using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UNO_Server.Game
{
    public enum CardColor { Red, Green, Blue, Yellow, Wild }
    public enum CardType { Number, Skip, Reverse, DrawTwo, Wild, WildDrawFour }

    public class Card
    {
        public CardColor Color { get; set; }
        public CardType Type { get; set; }
        public int Number { get; set; } = -1;

        public override string ToString()
        {
            return Type == CardType.Number
                ? $"{Color}-{Number}"
                : $"{Color}-{Type}";
        }
    }
}
