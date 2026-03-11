using System;
using System.Collections.Generic;
using System.Text;

namespace vehicleSystem.interfaces
{
    public  interface Ivehicle
    {
        void start ();
        void stop ();
        double CalculateFuelConsumption(double distance);
    }
}
