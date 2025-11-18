using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RestaurantSystem
{
    class Restaurant
    {
        private List<Menu_info> menu;
        private List<NewOrder> orders;

        public Restaurant()
        {
            menu = new List<Menu_info>();
            orders = new List<NewOrder>();
        }

        public void AddMenuItem(Menu_info item)
        {
            menu.Add(item);
        }

        public void ShowMenu()
        {
            Console.WriteLine("\n___Меню ресторану___");
            foreach (var i in menu)
                i.ShowInfo();
        }

        public void SearchMenuByName(string name)
        {
            Console.WriteLine($"\nПошук: {name}");
            var results = menu.Where(i => i.Name.ToLower().Contains(name.ToLower()));
            foreach (var i in results)
                i.ShowInfo();
        }

        public NewOrder CreateOrder(int table)
        {
            var order = new NewOrder(table);
            orders.Add(order);
            return order;
        }

        public void ShowActiveOrders()
        {
            Console.WriteLine("\n=== Активні замовлення ===");
            foreach (var o in orders.Where(o => o.Status != OrderStatus.Paid))
                o.ShowOrder();
        }

        public NewOrder FindOrder(int id)
        {
            return orders.FirstOrDefault(o => o.Id == id);
        }
    }

}
