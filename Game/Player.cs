using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UNO_Server.Game
{
    public class Player
    {
        public string Id { get; set; }
        public List<Card> Hand { get; set; } = new();
    }
}
