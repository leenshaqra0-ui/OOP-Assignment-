using ConsoleApp2.classes;
using ConsoleApp2.CLASSES;

Car car = new Car("Toyota");
Motorcycle bike = new Motorcycle("Honda");

car.Start();
car.Stop();
Console.WriteLine($"car fuel :{car.CalculateFuelConsumption(200)}");
