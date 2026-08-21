using WebApplication3.Dtos;
using WebApplication3.Entities;
using WebApplication3.Models;

namespace WebApplication3.Services.Abstract
{
    public interface ICarService
    {
        Task<List<Car>> Get();
        Task<PagedResult<Car>> GetAll(CarQueryParameters parameters);
        Task<Car?> Get(int id);
        Task<bool> Delete(Car car);
        Task<Car> Update(Car car);
        Task<Car> Add(Car car);
        int GetCarAge(Car car);
    }
}
