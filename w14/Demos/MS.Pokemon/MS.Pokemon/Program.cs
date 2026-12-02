namespace MS.Pokemon
{
    internal class Program
    {
        static void Main(string[] args)
        {
            /*
            ElectricPokemon p = new ElectricPokemon("Pikachu", 35, 55);
            Pokemon b = new Pokemon("Bulbasaur", 45);
            p.Energy = 150;
            FirePokemon c = new FirePokemon("Charmander", 40, 60);
            WaterPokemon s = new WaterPokemon("Squirtle", 40, 50);
            Pokemon r = new Pokemon("Ratatta", 20);
            ElectricPokemon e = new ElectricPokemon("Electabuzz", 65, 95);
            
            List<string> students = new List<string>();
            students.Add("JJ");
            students.Add("Ashton");
            students.Add("Mia");
            foreach (string student in students)
            {
                Console.WriteLine(student);
            }
            
            List<Pokemon> Team = new List<Pokemon>();
            Team.Add(p);
            Team.Add(b);
            Team.Add(c);
            Team.Add(s);
            Team.Add(r);
            Team.Add(e);
            foreach(Pokemon pokemon in Team)
            {
                Console.WriteLine("Name: " + pokemon.Name);
                Console.WriteLine("Energy: " + pokemon.Energy);
            }
            Console.WriteLine();
            Console.WriteLine();
            */
            Groceries m = new Groceries("Milk", 6.99);
            Groceries n = new Groceries("Nuts", 8.99);
            Groceries a = new Groceries("Apples", 5.99);
            List<Groceries> groceries = new List<Groceries>();
            groceries.Add(m);
            groceries.Add(n);
            groceries.Add(a);
            foreach(Groceries grocery in groceries)
            {
                Console.WriteLine("Name: " + grocery.Name);
                Console.WriteLine("Cost: " + grocery.Cost);
            }
        }
    }
}
