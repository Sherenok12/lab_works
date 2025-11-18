using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RestaurantSystem
{
   abstract class MenuCharacteristics
    {
        public string Name { get; set; }
        public double Price { get; set; }
        public string Category { get; set; }
        public double Volume { get; set; } 

        public MenuCharacteristics(string name, double price, string category, double volume)
        {
            Name = name;
            Price = price;
            Category = category;
            Volume = volume;
        }

        public virtual void ShowInfo()
        {
            Console.WriteLine($"{Name} - {Price} грн ({Volume} г/мл)");
        }
    }
}
