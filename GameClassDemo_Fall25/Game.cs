using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GameClassDemo_Fall25
{
    internal class Game
    {
        // default constructor - no parameters
        internal Game() 
        {
            Platform = "Xbox";
            GameColor = "Green";
        }

        // constructor with two parameters
        internal Game(string platform, string gameColor)
        {
            Platform = platform;
            GameColor = gameColor;
        }

        // for this class we will have automatic properties. It could be changed later
        internal string Platform {get;set;}
        internal string GameColor {get;set;}

        public override string ToString()
        {
            return "This platform is " + Platform + " and the color is " + GameColor;
        }
    }
}
