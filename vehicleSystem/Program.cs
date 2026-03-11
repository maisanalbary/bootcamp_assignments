using vehicleSystem.classes;
car car = new car(" toyota");
Motorcycle bike = new Motorcycle(" honda");

car.stop();
car.start();
 double carFuelConsumption=car.CalculateFuelConsumption(1000);
Console.WriteLine(carFuelConsumption);

bike.start();
bike.stop();
double bikeFuelConsumption=bike.CalculateFuelConsumption(1000);
Console.WriteLine (bikeFuelConsumption);

