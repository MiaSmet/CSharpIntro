using System;
using System.Collections.Generic;
using System.Text;

namespace MS.Pokemon
{
    internal class Groceries
    {
        public string Name { get; set; }
		private double _cost;

		public double Cost
		{
			get { return _cost; }
			set 
			{ 
				if (_cost < 0) Cost = 0;
				else _cost = value;
			}
		}
		public Groceries (string name, double cost)
		{
			Name = name;
			Cost = cost;
		}

	}
}
