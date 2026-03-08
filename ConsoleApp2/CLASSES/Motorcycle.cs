
using ConsoleApp2.ABSTRACT;

namespace ConsoleApp2.CLASSES
{
    public class Motorcycle : VehicleBase
    {
        public Motorcycle(string brand) : base(brand)
        {
        }

        public override void Stop()
        {
            log("car stopped");
        }

    }
}