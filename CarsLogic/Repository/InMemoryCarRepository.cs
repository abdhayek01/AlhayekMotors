using AlhayekCars.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AlhayekCars.Repository
{
    public class InMemoryCarRepository:ICarRepository
    {
        private readonly List<Car> _cars = new();

        public void Add(Car car)
        {
            _cars.Add(car);
        }

        public Car? GetById(int id)
        {
            foreach (Car car in _cars)
            {
                if (car.Id == id)
                {
                    return car;
                }
            }

            return null;
        }

        public List<Car> GetAll()
        {
            return _cars;
        }
    }
}
