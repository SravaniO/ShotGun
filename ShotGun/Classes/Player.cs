using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShotGun.Classes
{
    public class Player
    {
        public int Shots { get; private set; }

        public Player()
        {
            Shots = 0;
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

        public bool PlayerCanShoot()
        {
            return Shots > 0;
        }

        public bool PlayerCanUseShotgun()
        {
            return Shots >= 3;
        }

        public void Reset()
        {
            Shots = 0;
        }
    }
}
