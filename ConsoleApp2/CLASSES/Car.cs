
using ConsoleApp2.ABSTRACT;

namespace ConsoleApp2.classes
{
    public class Car : VehicleBase
    {
        private double baseConsumption;

        public Car(string brand) : base(brand)
        {
        }

        public override void Stop()
        {
            log("car stopped");
        }
        public override double CalculateFuelConsumption(double distance)
        {
            baseConsumption = base.CalculateFuelConsumption(distance);
            var result = baseConsumption * 1.10;
            return result;

        }
    }

}
