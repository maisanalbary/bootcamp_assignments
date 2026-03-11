using System;
using System.Collections.Generic;
using System.Text;
using vehicleSystem.interfaces;

namespace vehicleSystem.abstracts
{
    public abstract class VehicleBase : Ivehicle
    {
       public string Brand {  get; set; }
        public VehicleBase(string brand )
        {
            Brand = brand;
        }
        public void Log(string message)
        {
            Console.WriteLine($"{Brand}: {message}");
        }
         

        public virtual double CalculateFuelConsumption(double distance)
        {
            return distance* 0.1;
        }

        public virtual void start()
        {
            Log("vehicle started ...");
        }

        public abstract void stop();
       
    }
}
