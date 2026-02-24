using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AlhayekCars.Models
{
    public class Car
    {
        public int Id { get;  }
        public string Brand { get; }
        public string Model { get;  }
        public int Year { get; set; }
        public FuelType FuelType { get;  }

        public decimal BuyPrice { get; }
        public decimal? SellPrice { get; private set; }

        public bool IsSold => SellPrice != null;

        public Car(int id, string brand, string model, int year, FuelType fuelType, decimal buyPrice)
        {
            Id = id;
            Brand = brand;
            Model = model;
            Year = year;
            FuelType = fuelType;
            BuyPrice = buyPrice;
        }

        public void Sell(decimal sellPrice)
        {
            SellPrice = sellPrice;
        }
    }
}
