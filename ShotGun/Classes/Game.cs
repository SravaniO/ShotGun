using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShotGun.Classes
{
    public class Game
    {
        public Player Player { get; private set; }
        public Computer Computer { get; private set; }

        public Game()
        {
            Player = new Player();
            Computer = new Computer();
        }
        public string Winner(string playerMove, string computerMove)
        {
            if (playerMove == "Load" && computerMove == "Load")
            {
                Computer.Load();
                return "Both players loaded a shot.";
            }
            else if (playerMove == "Load" && computerMove == "Block")
            {
                return "The charging player gets a shot.";
            }
            else if (playerMove == "Block" && computerMove == "Block")
            {
                return "Nothing happens";
            }
            else if (playerMove == "Shoot" && computerMove == "Block")
            {
                Player.Shoot();
                return "The player who shoots loses a shot.";
            }
            else if (playerMove == "Shoot" && computerMove == "Shoot")
            {
                Player.Shoot();
                Computer.Shoot();
                return "Both players lose a shot.";
            }
            else if (playerMove == "Shoot" && computerMove == "Load")
            {
                Player.Shoot();
                Computer.Load();
                return "The player who shoots wins the game.";
            }
            else if (playerMove == "Load" && computerMove == "Shoot")
            {
                Player.Load();
                Computer.Shoot();
                return "Computer wins by shooting while player was loading!";
            }
            else if (playerMove == "Block" && computerMove == "Load")
            {
                Computer.Load();
                return "Computer loaded a shot.";
            }
            else if (playerMove == "Block" && computerMove == "Shoot")
            {
                Computer.Shoot();
                return "Computer loses a shot.";
            }
            else if (playerMove == "Shotgun")
            {
                return "Player wins with Shotgun.";
            }
            else if (computerMove == "Shotgun")
            {
                return "Computer wins with Shotgun.";
            }
            else
            {
                return "Unexpected outcome.";
            }
        }

        public void Reset()
        {
            Player.Reset();
            Computer.Reset();
        }
    }
}











    

