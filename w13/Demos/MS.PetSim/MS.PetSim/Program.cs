namespace MS.PetSim
{
    internal class Pet
    {
        //Properties
        public int Hunger { get; private set; }
        public int Energy { get; private set; }
        public string Name { get; set; }
        public string AnimalType { get; set; }
        //Constructor
        public Pet(string name, string animalType)
        {
            Name = name;
            AnimalType = animalType;
            Hunger = 25;
            Energy = 75;
        }
        public void Status()
        {
            Console.WriteLine("Name: " + Name);
            Console.WriteLine("Type: " + AnimalType);
            Console.WriteLine("Energy: " + Energy);
            Console.WriteLine("Hunger: " + Hunger);
        }
        public void Feed()
        {
            Hunger -= 20;
            if(Hunger < 0)
            {
                Hunger = 0;
            }
            Console.WriteLine("You fed " + Name + "!");
        }
        public void Play()
        {
            Energy -= 15;
            Hunger += 10;
            if(Energy <= 0)
            {
                Energy = 0;
            }
            if(Hunger > 100)
            {
                Hunger = 100;
            }
            Console.WriteLine("You played with " + Name + "!");
        }
        public void Rest()
        {
            Energy += 20;
            if(Energy > 100)
            {
                Energy = 100;
            }
            Console.WriteLine(Name + "took a nap!");
        }

    }
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("WELCOME TO THE PET CARE SIMULATOR");
            Console.WriteLine();

            //Get the information needed to create the pet
            Console.Write("What is your pet's name? ");
            string name = Console.ReadLine() ?? "";
            Console.Write("What type of animal is " + name + "? ");
            string type = Console.ReadLine() ?? "";

            //Create the pet
            Pet pet = new Pet(name, type);

            //Keep displaying the menu until the user wnats to leave
            Console.WriteLine();
            int choice = 0;
            while (choice !=5)
            {
                Console.WriteLine();
                Console.WriteLine("Pet Care Menu");
                Console.WriteLine("-------------");
                Console.WriteLine("1. View pet status");
                Console.WriteLine("2. Feed your pet");
                Console.WriteLine("3. Play with your pet");
                Console.WriteLine("4. Let your pet rest");
                Console.WriteLine("5. Exit");
                Console.WriteLine();
                Console.Write("Enter your choice: ");

                //tryparse to avoid crashes
                bool validNum = int.TryParse(Console.ReadLine(), out choice) && choice < 6 && choice > 0;
                if(!validNum)
                {
                    Console.WriteLine();
                    Console.WriteLine("Please enter a valid number");
                }
                else
                {
                    switch (choice)
                    {
                        case 1:
                            //Display status
                            pet.Status();
                            break;
                        case 2:
                            //Feed pet
                            pet.Feed();
                            break;
                        case 3:
                            //Play with pet
                            pet.Play();
                            break;
                        case 4:
                            //Let pet rest
                            pet.Rest();
                            break;
                        case 5:
                            Console.WriteLine();
                            Console.WriteLine("Thanks for taking care of " + pet.Name + "!");
                            break;
                        default:
                            break;
                    }
                }
            }
        }
    }
}
