using MassageBooking.Api.Api.DTOs.Clients;
using MassageBooking.Api.Domain.Entities;
using MassageBooking.Api.Infrastructure.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;


namespace MassageBooking.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ClientsController : ControllerBase
    {
        private readonly AppDbContext _db;
        public ClientsController(AppDbContext db) => _db = db;

        [HttpGet]
        public async Task<ActionResult<IEnumerable<ClientReadDto>>> GetAll()
        {
            // 1. Достать всех клиентов из БД
            // 2. Проецировать в ClientReadDto
            // 3. Вернуть OK(result)
            var query = _db.Clients.AsNoTracking();
            var items = await query 
                .Select(c => new ClientReadDto
            {
                Id = c.Id,
                FullName = c.FullName,
                Email = c.Email,
                Notes = c.Notes,
                Telegram = c.Telegram,
                CreatedAt = c.CreatedAt,
            }).ToListAsync();
            return Ok(items);
        }
        [HttpGet("{id:int}")]
        public async Task<ActionResult<ClientReadDto>> GetById(int id)
        {
            var query = _db.Clients.AsNoTracking();
            var item = await query
                .Where (c => c.Id == id)
                .Select(c => new ClientReadDto
                {
                    Id = c.Id,
                    FullName = c.FullName,
                    Email = c.Email,
                    Notes = c.Notes,
                    Telegram = c.Telegram,
                    CreatedAt = c.CreatedAt
                }).FirstOrDefaultAsync();

            if (item == null) return NotFound();

            return Ok(item);
        }
        [HttpPost]
        public async Task<ActionResult<ClientReadDto>> AddNewClient(ClientCreateDto clientCreateDto)
        {
            if (await _db.Clients.AnyAsync(c => c.Phone == clientCreateDto.Phone)) 
                return Conflict("Клиент с таким телефоном уже существует");
            var entity = new Client
            {
                Phone = clientCreateDto.Phone,
                FullName = clientCreateDto.FullName,
                Email = clientCreateDto.Email,
                Notes = clientCreateDto.Notes,
                Telegram = clientCreateDto.Telegram,
                CreatedAt = DateTime.UtcNow
            };

            _db.Clients.Add(entity);
            await _db.SaveChangesAsync();
            var readDto = new ClientReadDto
            {
                Id = entity.Id,
                FullName = entity.FullName,
                Email = entity.Email,
                Notes = entity.Notes,
                Telegram = entity.Telegram,
                CreatedAt = entity.CreatedAt,
                Phone = entity.Phone
            };
            return CreatedAtAction(
                nameof(GetById),
                new {id = entity.Id},
                readDto);
        }
        [HttpPut("{id:int}")]
        public async Task<IActionResult> UpdateClient(int id, ClientUpdateDto client)
        {
            var entity = await _db.Clients.FindAsync(id);
            if (entity == null) return NotFound();

            if(await _db.Clients.AnyAsync(c => c.Phone == client.Phone && c.Id != id)) 
                return Conflict("Телефон уже используется другим клиентом");
            entity.FullName = client.FullName;
            entity.Email = client.Email;
            entity.Notes = client.Notes;
            entity.Telegram = client.Telegram;
            entity.Phone = client.Phone;
            await _db.SaveChangesAsync();
            return NoContent();
        }
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> DeleteClient(int id)
        {
            var entity = await _db.Clients.FindAsync(id);
            if(entity == null) return NotFound();

            _db.Clients.Remove(entity);
            await _db.SaveChangesAsync();

            return NoContent();
        }
    }
}