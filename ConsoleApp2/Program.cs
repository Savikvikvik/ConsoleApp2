
Animal[] animals =
{
    new Animal("Зверь"),
    new Dog("Бобик"),
    new Cat("Мурка")
};
for (int i = 0; i < animals.Length; i++)
{
    Console.Write(animals[i].Name + ": ");
    animals[i].MakeSound();
}

public class Animal
{
    public string Name;

    public Animal(string name)
    {
        Name = name;
    }

    public virtual void MakeSound()
    {
        Console.WriteLine("Животное издает звук");
    }
}

public class Dog : Animal
{
    public Dog(string name) : base(name) { }

    public override void MakeSound()
    {
        Console.WriteLine("Гав-гав");
    }
}

public class Cat : Animal
{
    public Cat(string name) : base(name) { }

    public override void MakeSound()
    {
        Console.WriteLine("Мяу-мяу");
    }
}
