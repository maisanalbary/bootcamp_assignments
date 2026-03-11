using System;
using System.Collections.Generic;
using System.Text;
using vehicleSystem.abstracts;

namespace vehicleSystem.classes
{
    public class Motorcycle: VehicleBase
    {
        public Motorcycle(string brand ): base( brand ) { }

        public override void stop()
        {
            Log("motorcycle stopped");
        }

    }
}
