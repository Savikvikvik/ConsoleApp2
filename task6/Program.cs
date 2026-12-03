
using System;

class Product
{
    public string Name;

    public Product(string name)
    {
        Name = name;
    }

    public virtual double GetPrice()
    {
        return 0;
    }
}

class DigitalProduct : Product
{
    public double Price;

    public DigitalProduct(string name, double price) : base(name)
    {
        Price = price;
    }

    public override double GetPrice()
    {
        return Price;
    }
}

class PhysicalProduct : Product
{
    public double Price;
    public double ShippingCost;

    public PhysicalProduct(string name, double price, double shippingCost) : base(name)
    {
        Price = price;
        ShippingCost = shippingCost;
    }

    public override double GetPrice()
    {
        return Price + ShippingCost;
    }
}

class Program
{
    static void Main()
    {
        Product[] products = new Product[]
        {
            new DigitalProduct("Игра", 500),
            new PhysicalProduct("Клавиатура", 2000, 300),
            new DigitalProduct("Программа", 1000),
            new PhysicalProduct("Мышка", 800, 200)
        };

        double sum = 0;

        foreach (Product product in products)
        {
            Console.WriteLine(product.Name + " - " + product.GetPrice() + " руб.");
            sum += product.GetPrice();
        }

        Console.WriteLine("Общая стоимость: " + sum + " руб.");
    }
}
