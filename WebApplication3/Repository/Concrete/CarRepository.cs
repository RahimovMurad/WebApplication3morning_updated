using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;
using WebApplication3.Data;
using WebApplication3.Dtos;
using WebApplication3.Entities;
using WebApplication3.Models;
using WebApplication3.Repository.Abstract;

namespace WebApplication3.Repository.Concrete
{
    public class CarRepository : ICarRepository
    {
        private readonly CarContext _context;

        public CarRepository(CarContext context)
        {
            _context = context;
        }

        public async Task<Car> Add(Car car)
        {
            var createdCar = (await _context.Cars.AddAsync(car)).Entity;
            return createdCar;
        }

        public async Task Delete(Car car)
        {
            await Task.Run(() =>
            {
                _context.Cars.Remove(car);
            });
        }

        public Task<List<Car>> Get()
        {
            return _context.Cars.ToListAsync();
        }

        public async Task<Car?> Get(int id)
        {
            return await _context.Cars.SingleOrDefaultAsync(c => c.Id == id);
        }

        public async Task<PagedResult<Car>> GetAll(CarQueryParameters p)
        {
            var query = _context.Cars.AsQueryable();

            if (!string.IsNullOrWhiteSpace(p.Model))
                query = query.Where(c => c.Model!.Contains(p.Model));

            if (!string.IsNullOrWhiteSpace(p.Vendor))
                query = query.Where(c => c.Vendor!.Contains(p.Vendor));

            if (p.MinYear.HasValue)
                query = query.Where(c => c.Year >= p.MinYear.Value);

            if (p.MaxYear.HasValue)
                query = query.Where(c => c.Year <= p.MaxYear.Value);

            if (p.MinEngine.HasValue)
                query = query.Where(c => c.Engine >= p.MinEngine.Value);

            if (p.MaxEngine.HasValue)
                query = query.Where(c => c.Engine <= p.MaxEngine.Value);

            query = p.SortBy?.ToLower() switch
            {
                "vendor" => p.SortDesc ? query.OrderByDescending(c => c.Vendor) : query.OrderBy(c => c.Vendor),
                "model" => p.SortDesc ? query.OrderByDescending(c => c.Model) : query.OrderBy(c => c.Model),
                "year" => p.SortDesc ? query.OrderByDescending(c => c.Year) : query.OrderBy(c => c.Year),
                "engine" => p.SortDesc ? query.OrderByDescending(c => c.Engine) : query.OrderBy(c => c.Engine),
                _ => query.OrderBy(c => c.Id)
            };

            var totalCount = await query.CountAsync();

            var cars = await query
                .Skip((p.Page - 1) * p.PageSize)
                .Take(p.PageSize)
                .ToListAsync();

            return new PagedResult<Car>
            {
                items = cars,
                Page = p.Page,
                PageSize = p.PageSize,
                TotalCount = totalCount,
                TotalPages = (int)Math.Ceiling(totalCount / (double)p.PageSize),
            };
        }

        public async Task<bool> SaveChanges()
        {
            return (await _context.SaveChangesAsync()) > 0;
        }

        public async Task<Car> Update(Car car)
        {

            var updatedCar = await Task.Run(() =>
            {
                return _context.Cars.Update(car).Entity;
            });
            return updatedCar;
        }
    }
}
