using System;
using System.Collections.Generic;
using System.Text;

namespace MS.Pokemon
{
    internal class FirePokemon : Pokemon
    {
        public int FirePower { get; set; }
        public FirePokemon(string name, int energy, int firepower) : base(name, energy)
        {
            FirePower = firepower;
        }
        public void ShowFirePower()
        {
            Console.WriteLine($"{Name}'s fire power is {FirePower}");
        }
    }
}
