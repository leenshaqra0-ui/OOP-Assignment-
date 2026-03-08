namespace ConsoleApp2.INTERFACES
{
    internal interface IVehicle
    {
        void Start();
        void Stop();
        double CalculateFuelConsumption(double distance);
    }
}
