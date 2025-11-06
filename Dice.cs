using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab7_Plesko
{
    public class Dice
    {
        private int sides;
        private Random random = new Random();

        public Dice(int sides = 6)
        {
            this.sides = sides;
        }

        public int Roll()
        {
            return random.Next(1, this.sides + 1);
        }
    }
}
