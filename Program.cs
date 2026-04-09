using MyStruct;
using System.Text;

Console.InputEncoding = Encoding.UTF8;
Console.OutputEncoding = Encoding.UTF8;

Console.WriteLine("---Робота із структурами---");
Console.WriteLine("Що будемо вводити?");
Console.WriteLine("1. Тварин");
Console.WriteLine("2. Автомобілі");
Console.Write("-> ");

int choice = int.Parse(Console.ReadLine());

if (choice == 1)
{
    List<Animal> animals = new List<Animal>();

    do
    {
        Console.WriteLine("Вкажіть ім'я тварини:");
        string name = Console.ReadLine();

        if (string.IsNullOrWhiteSpace(name))
            break;

        Animal temp = new Animal();
        temp.name = name;

        Console.WriteLine("Вкажіть вік:");
        temp.age = int.Parse(Console.ReadLine());

        Console.WriteLine("Вкажіть вагу:");
        temp.weight = double.Parse(Console.ReadLine());

        animals.Add(temp);

    } while (true);

    Console.WriteLine("Куди вивести тварин?");
    Console.WriteLine("1. У файл");
    Console.WriteLine("2. На екран");
    Console.Write("-> ");
    int action = int.Parse(Console.ReadLine());

    if (action == 1)
    {
        using (StreamWriter writer = new StreamWriter("animals.txt"))
        {
            writer.WriteLine("---Список тварин---");
            foreach (Animal animal in animals)
            {
                writer.WriteLine($"Ім'я: {animal.name}\tВік: {animal.age}\tВага: {animal.weight}");
            }
        }

        Console.WriteLine("Дані записано у файл animals.txt");
    }
    else if (action == 2)
    {
        Console.WriteLine("---Список Ваших тварин---");
        foreach (Animal animal in animals)
        {
            Console.WriteLine($"Ім'я: {animal.name}\tВік: {animal.age}\tВага: {animal.weight}");
        }
    }
    else
    {
        Console.WriteLine("Невірний вибір.");
    }
}
else if (choice == 2)
{
    List<Car> cars = new List<Car>();

    do
    {
        Console.WriteLine("Вкажіть марку автомобіля:");
        string brand = Console.ReadLine();

        if (string.IsNullOrWhiteSpace(brand))
            break;

        Car temp = new Car();
        temp.brand = brand;

        Console.WriteLine("Вкажіть модель:");
        temp.model = Console.ReadLine();

        Console.WriteLine("Вкажіть колір:");
        temp.color = Console.ReadLine();

        Console.WriteLine("Вкажіть рік випуску:");
        temp.year = int.Parse(Console.ReadLine());

        Console.WriteLine("Вкажіть ціну:");
        temp.price = double.Parse(Console.ReadLine());

        cars.Add(temp);

    } while (true);

    Console.WriteLine("Куди вивести автомобілі?");
    Console.WriteLine("1. У файл");
    Console.WriteLine("2. На екран");
    Console.Write("-> ");
    int action = int.Parse(Console.ReadLine());

    if (action == 1)
    {
        using (StreamWriter writer = new StreamWriter("cars.txt"))
        {
            writer.WriteLine("---Список автомобілів---");
            foreach (Car car in cars)
            {
                writer.WriteLine($"Марка: {car.brand}\tМодель: {car.model}\tКолір: {car.color}\tРік: {car.year}\tЦіна: {car.price}");
            }
        }

        Console.WriteLine("Дані записано у файл cars.txt");
    }
    else if (action == 2)
    {
        Console.WriteLine("---Список Ваших автомобілів---");
        foreach (Car car in cars)
        {
            Console.WriteLine($"Марка: {car.brand}\tМодель: {car.model}\tКолір: {car.color}\tРік: {car.year}\tЦіна: {car.price}");
        }
    }
    else
    {
        Console.WriteLine("Невірний вибір.");
    }
}
else
{
    Console.WriteLine("Невірний вибір.");
}