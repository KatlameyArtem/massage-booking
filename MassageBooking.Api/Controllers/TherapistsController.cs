    using MassageBooking.Api.Api.DTOs.Therapists;
    using MassageBooking.Api.Domain.Entities;
    using MassageBooking.Api.Infrastructure.Data;
    using Microsoft.AspNetCore.Mvc;
    using Microsoft.EntityFrameworkCore;

    namespace MassageBooking.Api.Controllers
    {
        [ApiController]
        [Route("api/[controller]")]
        public class TherapistsController : ControllerBase
        {
            private readonly AppDbContext _db;
            public TherapistsController(AppDbContext db) => _db = db;

            [HttpGet]
            public async Task<ActionResult<IEnumerable<TherapistReadDto>>> GetAll(bool? onlyActive)
            {
                var query = _db.Therapists.AsNoTracking();
                if (onlyActive == true)
                {
                    query = query.Where(th => th.IsActive);
                } 
                var items = await query
                    .Select(th => new TherapistReadDto
                    {
                        Id = th.Id,
                        FullName = th.FullName,
                        Phone = th.Phone,
                        Specialization = th.Specialization,
                        IsActive = th.IsActive
                    }).ToListAsync();
                return Ok(items);
            }
            [HttpGet("{id:int}")]
            public async Task<ActionResult<TherapistReadDto>> GetById(int id)
            {
                var query = _db.Therapists.AsNoTracking();
                var item = await query
                    .Where(th => th.Id == id)
                    .Select(th => new TherapistReadDto
                    {
                        Id = th.Id,
                        FullName = th.FullName,
                        Phone = th.Phone,
                        Specialization = th.Specialization,
                        IsActive = th.IsActive
                    }).FirstOrDefaultAsync();

                if (item == null) return NotFound();


                return Ok(item);
            }
            [HttpPost]
            public async Task<ActionResult<TherapistReadDto>> AddNewTherapist(TherapistCreateDto therapistCreateDto)
            {
                if (await _db.Therapists.AnyAsync(th => th.FullName == therapistCreateDto.FullName))
                    return Conflict("Терапист с таким именем уже сущевствует");
                var entity = new Therapist
                {
                    FullName = therapistCreateDto.FullName,
                    Phone = therapistCreateDto.Phone,
                    Specialization = therapistCreateDto.Specialization,
                    IsActive = therapistCreateDto.IsActive
                };
                _db.Therapists.Add(entity);
                await _db.SaveChangesAsync();
                var readDto = new TherapistReadDto
                {
                    Id = entity.Id,
                    FullName = entity.FullName,
                    Phone = entity.Phone,
                    Specialization = entity.Specialization,
                    IsActive = entity.IsActive
                };
                return CreatedAtAction(nameof(GetById), new {id =  entity.Id}, readDto);
            }
            [HttpPut("{id:int}")]
            public async Task<IActionResult> UpdateTherapists(int id, TherapistUpdateDto therapistUpdateDto)
            {
                var entity = await _db.Therapists.FindAsync(id);
                if(entity == null) return NotFound();

            if (await _db.Therapists.AnyAsync(th => th.FullName == therapistUpdateDto.FullName))
                return Conflict("Терапист с таким именем уже сущевствует");
                entity.FullName = therapistUpdateDto.FullName;
                entity.Phone = therapistUpdateDto.Phone;
                entity.Specialization = therapistUpdateDto.Specialization;
                await _db.SaveChangesAsync();
                return NoContent();
            }
            [HttpDelete("{id:int}")]
            public async Task<IActionResult> DeleteTherapist(int id)
            {
                var entity = await _db.Therapists.FindAsync(id);
                if(entity == null) return NotFound();

                _db.Therapists.Remove(entity);
                await _db.SaveChangesAsync();

                return NoContent();
            }
        }
    }
