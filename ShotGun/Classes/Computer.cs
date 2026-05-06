using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShotGun.Classes
{
    public class Computer
    {
        public int Shots { get; private set; }
        private Random random;

        public Computer()
        {
            Shots = 0;
            random = new Random();
        }

        public void Load()
        {
            Shots++;
        }

        public void Shoot()
        {
            if (Shots > 0)
            {
                Shots--;
            }
        }

        public bool ComputerCanShoot()
        {
            return Shots > 0;
        }

        public bool ComputerCanUseShotgun()
        {
            return Shots >= 3;
        }

        public string ComputerGetMove()
        {
            string[] moves = { "Shoot", "Load", "Block" };
            return moves[random.Next(moves.Length)];
        }

        public void Reset()
        {
            Shots = 0;
        }
    }
}
