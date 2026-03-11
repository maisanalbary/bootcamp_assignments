using System;
using System.Collections.Generic;
using System.Text;
using vehicleSystem.abstracts;

namespace vehicleSystem.classes
{
    public class car: VehicleBase
    {
        public car(string brand): base(brand) // cause abstract has constructor with parameter
        {
        }

        public override double CalculateFuelConsumption(double distance)
        {
            double baseConsumption= base.CalculateFuelConsumption(distance);
            return baseConsumption+0.1;
        }

        public override void stop()
        {
            Log(" car stopped..");
        }

    }
}
