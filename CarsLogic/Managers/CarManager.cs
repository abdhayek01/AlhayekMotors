using AlhayekCars.Models;
using AlhayekCars.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CarsLogic.Managers
{
    public interface ICarManager
    {
        public void BuyCar(int id, string brand, string model, int year, FuelType fuelType, decimal buyPrice);

        public List<Car> GetAll();

        public Car GetCarbyId(int Id);

        public bool SellCar(int id, decimal sellPrice);

        public decimal GetTotalProfitOrLoss();
    }
    public class CarManager:ICarManager
    {
        private readonly ICarRepository _repo;

        public CarManager(ICarRepository repo)
        {
            _repo = repo;
        }

        public void BuyCar(int id, string brand, string model, int year, FuelType fuelType, decimal buyPrice)
        {
            CheckCarManifactureYear(year);
            CheckCarBrand(brand);
           

            _repo.Add(new Car(id, brand.Trim(), model.Trim(), year, fuelType, buyPrice));
        }
        private void CheckCarManifactureYear(int year)
        {
            if (year < 1950 || year > 2026)
                throw new ArgumentException("Year must be between 1950 and 2026.");
        }
        private void CheckCarBrand(string brand)
        {
            if (string.IsNullOrWhiteSpace(brand))
                throw new ArgumentException("Brand is required.");
        }

        public List<Car> GetAll()
        { 
            return _repo.GetAll();
        }

        public Car GetCarbyId(int Id)
        { 
            return _repo.GetById(Id);
        }
        public bool SellCar(int id, decimal sellPrice)
        {
            var car = _repo.GetById(id);
            if (car == null) return false;
            if (car.IsSold) return false;

            car.Sell(sellPrice);
            return true;
        }

        public decimal GetTotalProfitOrLoss()
        {
            decimal total = 0;

            foreach (var car in _repo.GetAll())
            {
                if (car.SellPrice != null)
                {
                    total += car.SellPrice.Value - car.BuyPrice;
                }
            }

            return total;
        }

    }
}
