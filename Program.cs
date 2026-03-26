using ConsoleApp11;
static void Main(string[] args)
{

    Garage myGarage = new Garage();
    Car carno1 = new Car("Toyota", "Corolla", 2020, "Gasoline", 4);
    Motorcycle motono1 = new Motorcycle("Harley-Davidson", "Street 750", 2019, "Gasoline", 750);
    Truck truckno1 = new Truck("Ford", "F-150", 2021, 1000);

    Car old = new Car("Motorwagen", "Benz", 1886, "Gasoline", 2);
    myGarage.AddVehicle(carno1);
    myGarage.AddVehicle(motono1);
    myGarage.AddVehicle(truckno1);
    myGarage.ShowAllVehicles();
    Console.WriteLine("Zəhmət olmasa yeni Avtomobil (Car) məlumatlarını daxil edin:");

    Console.WriteLine("Brand: ");
    string brand = Console.ReadLine();
    Console.WriteLine("Model: ");
    string model = Console.ReadLine();
    Console.WriteLine("Year: ");
    int year= int.Parse(Console.ReadLine());
    Console.WriteLine("FuelType: ");
    string fuelType = Console.ReadLine();
    Console.WriteLine("Doorcount");
    int doorCount = int.Parse(Console.ReadLine());
    Console.WriteLine("EngineSize: ");
string engineSize = Console.ReadLine();
    Console.WriteLine("LoadCapacity: ");
    double loadCapacity = double.Parse(Console.ReadLine());
    Car userCar = new Car(brand, model, year, fuelType, doorCount);
    myGarage.AddVehicle(userCar);
    myGarage.ShowAllVehicles();

    Console.WriteLine("Proqramı bitirmək üçün Enter düyməsinə basın...");
    Console.ReadLine();




}