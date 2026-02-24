using AlhayekCars;
using AlhayekCars.Models;
using AlhayekCars.Repository;
using AlhayekCars.Services;
using CarsLogic.Managers;


ICarRepository repo = new InMemoryCarRepository();
ICarManager carManager = new CarManager(repo);

bool running = true;

while (running)
{
    Console.WriteLine("\n===== Alhayek Cars =====");
    Console.WriteLine("1. Buy Car");
    Console.WriteLine("2. Sell Car");
    Console.WriteLine("3. Show All Cars");
    Console.WriteLine("4. Show Profit/Loss");
    Console.WriteLine("5. Exit");
    Console.Write("Choose option: ");

    var choice = Console.ReadLine();

    switch (choice)
    {
        case "1":

            int id;
            while (true)
            {
                Console.Write("Car Id: ");
                if (int.TryParse(Console.ReadLine(), out id))
                    break;

                Console.WriteLine("Invalid Id. Please enter a number.");
            }

            string brand;
            while (true)
            {
                Console.Write("Brand  ");
                brand = Console.ReadLine()!;

                if (!string.IsNullOrWhiteSpace(brand) 
                   )
                    break;

                Console.WriteLine("Invalid brand..");
            }

            Console.Write("Model: ");
            string model = Console.ReadLine()!;

            int year;
            while (true)
            {
                Console.Write("Year (1950 - 2026): ");
                if (int.TryParse(Console.ReadLine(), out year) &&
                    year >= 1950 && year <= 2026)
                    break;

                Console.WriteLine("Invalid year. Must be between 1950 and 2026.");
            }

            FuelType fuelType;
            while (true)
            {
                Console.WriteLine("Fuel Type:");
                Console.WriteLine("0 = Petrol");
                Console.WriteLine("1 = Diesel");
                Console.WriteLine("2 = Electric");
                Console.WriteLine("3 = Hybrid");
                Console.Write("Choose fuel number: ");

                if (int.TryParse(Console.ReadLine(), out int fuelChoice) &&
                    Enum.IsDefined(typeof(FuelType), fuelChoice))
                {
                    fuelType = (FuelType)fuelChoice;
                    break;
                }

                Console.WriteLine("Invalid fuel type. Choose 0,1,2 or 3.");
            }

            decimal buyPrice;
            while (true)
            {
                Console.Write("Purchase Price: ");
                if (decimal.TryParse(Console.ReadLine(), out buyPrice) &&
                    buyPrice > 0)
                    break;

                Console.WriteLine("Invalid price. Enter positive number.");
            }

            carManager.BuyCar(id, brand, model, year, fuelType, buyPrice);
            Console.WriteLine("Car added successfully.");
            break;

        case "2":
            int sellId;
            while (true)
            {
                Console.Write("Car Id to sell: ");
                if (int.TryParse(Console.ReadLine(), out sellId))
                    break;

                Console.WriteLine("Invalid Id. Please enter a number.");
            }

            decimal sellPrice;
            while (true)
            {
                Console.Write("Sell Price: ");
                if (decimal.TryParse(Console.ReadLine(), out sellPrice) && sellPrice > 0)
                    break;

                Console.WriteLine("Invalid price. Enter positive number.");
            }

            bool sold = carManager.SellCar(sellId, sellPrice);

            if (sold)
                Console.WriteLine("Car sold successfully.");
            else
                Console.WriteLine("Car not found or already sold.");

            break;

        case "3":
            var cars = carManager.GetAll();

            foreach (var car in cars)
            {
                Console.WriteLine(
                    $"Id:{car.Id}, {car.Brand} {car.Model}, Year:{car.Year}, Fuel:{car.FuelType}, Buy:{car.BuyPrice}, Sold:{car.IsSold}, Sell:{car.SellPrice}"
                );
            }
            break;

        case "4":
            decimal total = carManager.GetTotalProfitOrLoss();
            Console.WriteLine($"Total Profit/Loss = {total}");
            Console.WriteLine(total >= 0 ? "Status: PROFIT " : "Status: LOSS ");
            break;

        case "5":
            running = false;
            break;

        default:
            Console.WriteLine("Invalid option.");
            break;
    }
}