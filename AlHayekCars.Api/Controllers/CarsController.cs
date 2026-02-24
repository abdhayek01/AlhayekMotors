using AlhayekCars.Models;
using AlhayekCars.Repository;
using CarsLogic.Managers;
using Microsoft.AspNetCore.Mvc;

namespace AlHayekCars.Api.Controllers
{
    public class CarsController : Controller
    {

        private readonly ICarManager _carManager;

        public CarsController(ICarManager carManager)
        {
            _carManager = carManager;
        }


        [HttpGet]
        [Route("GetCars")]
        public IActionResult GetCars()
        {
            var result = _carManager.GetAll();
            return Ok(result);
        }

        [HttpGet]
        [Route("GetCarbyId")]
        public IActionResult GetCarbyId([FromQuery]int Id)
        {
            var result = _carManager.GetCarbyId(Id);
            return Ok(result);
        }

        [HttpPost]
        [Route("AddCar")]
        public IActionResult AddCar([FromBody]Car car)
        {
            _carManager.BuyCar(car.Id, car.Brand, car.Model, car.Year, car.FuelType, car.BuyPrice);
            return Ok();
        }

        [HttpPut]
        [Route("SellCar")]
        public IActionResult SellCar([FromQuery] int Id, decimal sellPrice)
        {
            bool result = _carManager.SellCar(Id, sellPrice);
            return Ok(result);
        }
        [HttpGet]
        [Route("GetTotalProfitOrLoss")]
        public IActionResult GetTotalProfitOrLoss()
        {
            var result = _carManager.GetTotalProfitOrLoss();
            return Ok(result);
        }
        }
}
