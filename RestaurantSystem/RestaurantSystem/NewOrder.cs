using System;
using System.Collections.Generic;
using System.Linq;

namespace RestaurantSystem
{
    internal class NewOrder
    {
        private static int nextId = 1;              
        public int Id { get; private set; }          
        public int TableNumber { get; private set; } 
        public OrderStatus Status { get; private set; } 
        private List<Menu_info> items;        

        public NewOrder(int tableNumber)
        {
            Id = nextId++;
            TableNumber = tableNumber;
            Status = OrderStatus.New;
            items = new List<Menu_info>();
        }

        public void AddItem(Menu_info item)
        {
            items.Add(item);
        }

        public void RemoveItem(string name)
        {
            var found = items.FirstOrDefault(i => i.Name == name);
            if (found != null)
                items.Remove(found);
        }

        public double GetTotal()
        {
            return items.Sum(i => i.Price);
        }

        public void ChangeStatus(OrderStatus newStatus)
        {
            Status = newStatus;
        }

        public void ShowOrder()
        {
            Console.WriteLine($"\nЗамовлення #{Id} (Стіл {TableNumber}), статус: {Status}");
            foreach (var i in items)
            {
                if (i is MenuCharacteristics item)
                    item.ShowInfo();
                else
                    Console.WriteLine($"{i.Name} - {i.Price} грн");

            }
            Console.WriteLine($"Разом: {GetTotal()} грн");
        }
    }
}
