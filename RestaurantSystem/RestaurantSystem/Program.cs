using System;

namespace RestaurantSystem
{
    class Program
    {
        static void Main(string[] args)
        {
            Restaurant restaurant = new Restaurant();

            restaurant.AddMenuItem(new Dish("Паста з куркою", 120, "Основна страва", 300, "з вершковим соусом"));
            restaurant.AddMenuItem(new Dish("Салат Цезар", 80, "Салат", 200, "з куркою та соусом Цезар"));
            restaurant.AddMenuItem(new Drink("Сік апельсиновий", 40, "Напій", 250, false));
            restaurant.AddMenuItem(new Drink("Вино червоне", 150, "Напій", 150, true));

            restaurant.ShowMenu();

            restaurant.SearchMenuByName("паста");

            NewOrder order1 = restaurant.CreateOrder(1);
            order1.AddItem(new Dish("Паста з куркою", 120, "Основна страва", 300, "з вершковим соусом"));
            order1.AddItem(new Drink("Сік апельсиновий", 40, "Напій", 250, false));

            NewOrder order2 = restaurant.CreateOrder(2);
            order2.AddItem(new Dish("Салат Цезар", 80, "Салат", 200, "з куркою та соусом Цезар"));
            order2.AddItem(new Drink("Вино червоне", 150, "Напій", 150, true));

            restaurant.ShowActiveOrders();


            order1.ChangeStatus(OrderStatus.Ready);

            Console.WriteLine("\n___Після зміни статусу першого замовлення ___");
            restaurant.ShowActiveOrders();

        }
    }
}
