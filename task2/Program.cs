Vehicle[] vehicles =
{
    new Vehicle(40, 2),
    new Car(110, 5),
    new Bicycle(25, 1)
};
for (int i = 0; i < vehicles.Length; i++)
{
    vehicles[i].Move();
}

public class Vehicle
{
    public int Speed;
    public int Passengers;

    public Vehicle(int speed, int passengers)
    {
        Speed = speed;
        Passengers = passengers;
    }

    public virtual void Move()
    {
        Console.WriteLine("Транспорт движется");
    }
}

public class Car : Vehicle
{
    public Car(int speed, int passengers) : base(speed, passengers) { }

    public override void Move()
    {
        Console.WriteLine($"Машина едет со скоростью {Speed} км/ч");
    }
}

public class Bicycle : Vehicle
{
    public Bicycle(int speed, int passengers) : base(speed, passengers) { }

    public override void Move()
    {
        Console.WriteLine($"Велосипед движется со скоростью {Speed} км/ч");
    }
}