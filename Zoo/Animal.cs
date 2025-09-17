using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Zoo
{
    public class Animal
    {
        public string Name;
        public string Diet;
        private string species;
        public string GetSpecies
        {
            get { return species; }
            set { species = value; }
        }


        public Animal(string name, string getSpecies, string diet)
        {
            Name = name;
            GetSpecies = getSpecies;
            Diet = diet;



        }

        public virtual void MakeSound()
        {
            Console.WriteLine("Some sound!");
        }

        public virtual void PrintInfo()
        {
            Console.WriteLine($"my name is {Name} and i am a {GetSpecies}, {GetSpecies}'s are {Diet}");
        }


    }
}
