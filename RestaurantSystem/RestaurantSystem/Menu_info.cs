using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RestaurantSystem
{
    public interface Menu_info
    {
        string Name { get; }
        double Price { get; }
        string Category { get; }
        double Volume { get; }
        void ShowInfo();
    }
}
