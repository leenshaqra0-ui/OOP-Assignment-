using System;
using System.Collections.Generic;
using System.Text;

using ConsoleApp2.INTERFACES;

namespace ConsoleApp2.ABSTRACT
{
    public abstract class VehicleBase : IVehicle
    {
        public string Brand { get; set; }
        public VehicleBase(string brand)
        {
            Brand = brand;
        }
        public void log(string message)
        {
            Console.WriteLine($" [{Brand}] {message}");
        }

        public virtual void Start()
        {
            log("Vehicle Started .");
        }

        public abstract void Stop();

        public virtual double CalculateFuelConsumption(double distance)
        {
            return distance * 0.1;
        }
    }
}
