using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Module_5._0
{
    internal class Product
    {
        private string name;
        private int quantity;
        private decimal price;

        public string Name
        {
            get => name;
            set => name = value;
        }

        public int Quantity
        {
            get => quantity;
            set
            {
                if (value < 0)
                {
                    Console.WriteLine("Quantity cannot be negative! Set to 0.");
                    quantity = 0;
                }
                else
                {
                    quantity = value;
                }
            }
        }

        public decimal Price
        {
            get => price;
            set
            {
                if (value < 0)
                {
                    Console.WriteLine("Price cannot be negative! Set to 0.");
                    price = 0;
                }
                else
                {
                    price = value;
                }
            }
        }

        public Product(string name, int quantity, decimal price)
        {
            Name = name;
            Quantity = quantity;
            Price = price;
        }

        public static Product operator +(Product p, int amount)
        {
            return new Product(p.Name, p.Quantity + amount, p.Price);
        }

        public static Product operator -(Product p, int amount)
        {
            int newQty = p.Quantity - amount;
            if (newQty < 0)
            {
                newQty = 0;
            }
            return new Product(p.Name, newQty, p.Price);
        }

        public static bool operator ==(Product a, Product b)
        {
            if (ReferenceEquals(a, b))
            {
                return true;
            }
            if (a is null || b is null)
            {
                return false;
            }
            return a.Price == b.Price;
        }

        public static bool operator !=(Product a, Product b)
        {
            return !(a == b);
        }

        public static bool operator >(Product a, Product b)
        {
            return a.Quantity > b.Quantity;
        }

        public static bool operator <(Product a, Product b)
        {
            return a.Quantity < b.Quantity;
        }

        public override string ToString()
        {
            return $"{Name}: {Quantity} products, {Price}";
        }
    }
}
