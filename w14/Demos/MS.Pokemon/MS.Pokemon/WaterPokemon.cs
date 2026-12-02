using System;
using System.Collections.Generic;
using System.Text;

namespace MS.Pokemon
{
        internal class WaterPokemon : Pokemon
        {
            public int WaterPower { get; set; }
            public WaterPokemon(string name, int energy, int waterpower) : base(name, energy)
            {
                WaterPower = waterpower;
            }
            public void ShowWaterPower()
            {
                Console.WriteLine($"{Name}'s water power is {WaterPower}");
            }
        }
}
