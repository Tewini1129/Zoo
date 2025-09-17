namespace Zoo
{
    internal class Program
    {
        static void Main(string[] args)
        {

            List<Animal> animals = new List<Animal>()
            {
                new Animal("William", "Dog", "herbivore"),
                new Animal("Anastasia", "Tiger", "Carnivore"),
                new Animal("Filip", "Elephant", "Omnivore"),
            };

            foreach(Animal a in animals)
            {
                a.PrintInfo();
            }

            
            

            


        }
    }
}
