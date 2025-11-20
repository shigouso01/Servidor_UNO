using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UNO_Server.Game
{
    public class GameState
    {
        public Deck Deck { get; set; } = new();
        public Stack<Card> DiscardPile { get; set; } = new();
        public List<Player> Players { get; set; } = new();

        public int CurrentPlayerIndex { get; set; } = 0;
        public int Direction { get; set; } = 1; // 1 = normal, -1 = reverse
    }
}
