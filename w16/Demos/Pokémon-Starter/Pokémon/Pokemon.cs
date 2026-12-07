using System;
using System.Collections.Generic;
using System.Text;

namespace Pokémon
{
    internal class Pokemon
    {
        public string Name { get; set; }
        public int Level { get; set; }
        public int Energy { get; set; }

        //Default parameters
        public Pokemon(string name, int level = 5, int energy = 100)
        {
            Name = name;
            Level = level;
            Energy = energy;
        }





        //Overloaded Constructors
        //public Pokemon(string name, int level, int energy)
        //{
        //    Name = name;
        //    Level = level;
        //    Energy = energy;
        //}

        //public Pokemon(string name, int level)
        //{
        //    Name = name;
        //    Level = level;
        //    Energy = 100;
        //}
        //public Pokemon(string name)
        //{
        //    Name = name;
        //    Level = 5;
        //    Energy = 100;
        //}
    }
}
