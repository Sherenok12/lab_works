using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace RestaurantSystem
{
    class Drink : MenuCharacteristics, Menu_info
    {
        public bool IsAlcoholic { get; set; }

        public Drink(string name, double price, string category, double volume, bool isAlcoholic)
            : base(name, price, category, volume)
        {
            IsAlcoholic = isAlcoholic;
        }

        public override void ShowInfo()
        {
            string type = IsAlcoholic ? "алкогольний" : "безалкогольний";
            Console.WriteLine($"{Name} - {Price} грн ({Volume} мл, {type})");
        }
    }
}
