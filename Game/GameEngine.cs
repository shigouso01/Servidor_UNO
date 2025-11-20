using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UNO_Server.Game
{
    public class GameEngine
    {
        public GameState State { get; private set; } = new();

        public Player AddPlayer(string id)
        {
            var player = new Player { Id = id };
            State.Players.Add(player);
            return player;
        }

        public void StartGame()
        {
            foreach (var p in State.Players)
                for (int i = 0; i < 7; i++)
                    p.Hand.Add(State.Deck.Draw());

            var first = State.Deck.Draw();
            State.DiscardPile.Push(first);

            Console.WriteLine($"Juego iniciado. Primera carta: {first}");
        }

        public bool PlayCard(Player player, Card card)
        {
            var top = State.DiscardPile.Peek();

            bool valid =
                card.Color == top.Color ||
                card.Type == top.Type ||
                card.Color == CardColor.Wild;

            if (!valid) return false;

            player.Hand.Remove(card);
            State.DiscardPile.Push(card);

            return true;
        }
    }
}
