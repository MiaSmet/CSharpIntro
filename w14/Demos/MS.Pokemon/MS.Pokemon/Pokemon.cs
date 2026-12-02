using System;
using System.Collections.Generic;
using System.Text;

namespace MS.Pokemon
{
    internal class Pokemon
    {
        public string Name { get; set; }
        private int _energy;

        public int Energy
        {
            get { return _energy; }
            set 
            {
                if(value < 0)
                {
                    _energy = 0;
                }
                else if(value > 100)
                {
                    value = 100;
                }
                else
                {
                    _energy = value;
                }
            }
        }

        public Pokemon(string name, int energy)
        {
            Name = name;
            Energy = energy;
        }
    }
}
