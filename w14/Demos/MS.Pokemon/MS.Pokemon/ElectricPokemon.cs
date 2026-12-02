using System;
using System.Collections.Generic;
using System.Text;

namespace MS.Pokemon
{
    internal class ElectricPokemon : Pokemon
    {
        public int ElectricPower { get; set; }
        public ElectricPokemon(string name, int energy, int electricpower) : base(name, energy)
        {
            ElectricPower = electricpower;
        }
        public void ShowElectricPower()
        {
            Console.WriteLine($"{Name}'s electric power is {ElectricPower}");
        }
    }
}
