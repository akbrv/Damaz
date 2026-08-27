using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Damaz.Models;
using Damaz.DTOs.City;
using AutoMapper;

namespace Damaz.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CitiesController : ControllerBase
    {
        private readonly HeyvanAlqiSatqisiContext _context;
        private readonly IMapper _mapper;

        public CitiesController(HeyvanAlqiSatqisiContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        // 1. Bütün şəhərləri gətir
        [HttpGet]
        public async Task<ActionResult<IEnumerable<CityDto>>> GetCities()
        {
            var cities = await _context.Cities.ToListAsync();
            return Ok(_mapper.Map<IEnumerable<CityDto>>(cities));
        }

        // 2. İD-yə görə tək şəhər gətir
        [HttpGet("{id}")]
        public async Task<ActionResult<CityDto>> GetCity(int id)
        {
            var city = await _context.Cities.FindAsync(id);

            if (city == null)
                return NotFound("Şəhər tapılmadı.");

            return Ok(_mapper.Map<CityDto>(city));
        }

        // 3. Yeni şəhər əlavə et
        [HttpPost]
        public async Task<ActionResult<CityDto>> CreateCity(CreateCityDto dto)
        {
            var city = _mapper.Map<City>(dto);

            _context.Cities.Add(city);
            await _context.SaveChangesAsync();

            var resultDto = _mapper.Map<CityDto>(city);

            return CreatedAtAction(nameof(GetCity), new { id = city.Id }, resultDto);
        }

        // 4. Şəhəri yenilə
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateCity(int id, UpdateCityDto dto)
        {
            if (id != dto.Id)
                return BadRequest("URL-dəki ID ilə göndərilən məlumatın ID-si üst-üstə düşmür.");

            var city = await _context.Cities.FindAsync(id);

            if (city == null)
                return NotFound("Şəhər tapılmadı.");

            _mapper.Map(dto, city);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        // 5. Şəhəri sil
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteCity(int id)
        {
            var city = await _context.Cities.FindAsync(id);

            if (city == null)
                return NotFound("Şəhər tapılmadı.");

            _context.Cities.Remove(city);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}