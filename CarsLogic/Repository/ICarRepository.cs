using AlhayekCars.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AlhayekCars.Repository
{
    public interface ICarRepository
    {
        void Add(Car car);
        Car? GetById(int id);
        List<Car> GetAll();
    }
}
