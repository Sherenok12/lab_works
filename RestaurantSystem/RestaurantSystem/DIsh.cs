using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace RestaurantSystem
{
    class Dish : MenuCharacteristics, Menu_info
    {
        public string Description { get; set; }

        public Dish(string name, double price, string category, double weight, string description)
            : base(name, price, category, weight)
        {
            Description = description;
        }

        public override void ShowInfo()
        {
            Console.WriteLine($"{Name} - {Price} грн ({Volume} г, {Description})");
        }
    }
}
