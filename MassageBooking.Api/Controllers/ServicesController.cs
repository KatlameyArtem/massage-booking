using MassageBooking.Api.Api.DTOs.Services;
using MassageBooking.Api.Domain.Entities;
using MassageBooking.Api.Infrastructure.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace MassageBooking.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ServicesController: ControllerBase
    {
        private readonly AppDbContext _db;
        public ServicesController(AppDbContext db) => _db = db;
        [HttpGet]
        public async Task<ActionResult<IEnumerable<ServiceReadDto>>> GetAll(bool? onlyActive)
        {
            var query = _db.Services.AsNoTracking();
            if (onlyActive == true)
            {
                query = query.Where(s => s.IsActive);
            }
            var items = await query
                .Select(s => new ServiceReadDto
            {
                Id = s.Id,
                Name = s.Name,
                DurationMinutes = s.DurationMinutes,
                Price = s.Price,
                IsActive = s.IsActive
            }).ToListAsync();
            return Ok(items);
        }
        [HttpGet("{id:int}")]
        public async Task<ActionResult<ServiceReadDto>> GetById(int id)
        {
            var query = _db.Services.AsNoTracking();
            var item = await query
                .Where(s => s.Id == id)
                .Select(s => new ServiceReadDto
                {
                    Id = s.Id,
                    Name = s.Name,
                    DurationMinutes = s.DurationMinutes,
                    Price = s.Price,
                    IsActive = s.IsActive
                }).FirstOrDefaultAsync();
            if (item == null) return NotFound();

            return Ok(item);
        }
        [HttpPost]
        public async Task<ActionResult<ServiceReadDto>> AddNewService(ServiceCreateDto serviceCreateDto)
        {
            if (await _db.Services.AnyAsync(s => s.Name == serviceCreateDto.Name))
                return Conflict("Услуга с таким названием уже сущевствует");
            var entity = new Service
            {
                Price = serviceCreateDto.Price,
                Name = serviceCreateDto.Name,
                IsActive = serviceCreateDto.IsActive,
                DurationMinutes = serviceCreateDto.DurationMinutes
            };
            _db.Services.Add(entity);
            await _db.SaveChangesAsync();
            var readDto = new ServiceReadDto
            {
                Name = entity.Name,
                DurationMinutes = entity.DurationMinutes,
                IsActive = entity.IsActive,
                Price = entity.Price,
                Id = entity.Id
            };
            return CreatedAtAction(
                nameof(GetById), new { id = entity.Id }, readDto);
        }
        [HttpPut("{id:int}")]
        public async Task<IActionResult> UpdateServices(int id, ServiceUpdateDto serviceUpdateDto)
        {
            var entity = await _db.Services.FindAsync(id);
            if (entity == null) return NotFound();

            if (await _db.Services.AnyAsync(s => s.Name == serviceUpdateDto.Name && s.Id != id))
                return Conflict("Услуга с таким именем уже сущевствует");
            entity.DurationMinutes = serviceUpdateDto.DurationMinutes;
            entity.IsActive = serviceUpdateDto.IsActive;
            entity.Name = serviceUpdateDto.Name;
            entity.Price = serviceUpdateDto.Price;
            await _db.SaveChangesAsync();
            return NoContent();
        }
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> DeleteService(int id)
        {
            var entity = await _db.Services.FindAsync(id);
            if(entity == null) return NotFound();

            _db.Services.Remove(entity);
            await _db.SaveChangesAsync();

            return NoContent();
        }
    }
}
