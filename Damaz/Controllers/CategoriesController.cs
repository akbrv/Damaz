using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Damaz.Models;
using Damaz.DTOs.Category;
using AutoMapper;

namespace Damaz.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CategoriesController : ControllerBase
    {
        private readonly HeyvanAlqiSatqisiContext _context;
        private readonly IMapper _mapper;

        public CategoriesController(HeyvanAlqiSatqisiContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        // 1. Yalnız Əsas kateqoriyaları (alt kateqoriyaları ilə birlikdə) gətir
        [HttpGet]
        public async Task<ActionResult<IEnumerable<CategoryDto>>> GetCategories()
        {
            // Yalnız ParentCategoryId null olanları (Əsas kateqoriyalar) seçirik
            // Və onlara aid alt kateqoriyaları Include ilə yükləyirik
            var categories = await _context.Categories
                .Where(c => c.ParentCategoryId == null)
                .Include(c => c.SubCategories)
                .ToListAsync();

            var categoriesDto = _mapper.Map<IEnumerable<CategoryDto>>(categories);

            return Ok(categoriesDto);
        }

        // 1.1 YENİ: Yalnız müəyyən bir ata kateqoriyanın alt kateqoriyalarını gətir (UI üçün)
        [HttpGet("{parentId}/subcategories")]
        public async Task<ActionResult<IEnumerable<CategoryDto>>> GetSubCategories(int parentId)
        {
            var subCategories = await _context.Categories
                .Where(c => c.ParentCategoryId == parentId)
                .ToListAsync();

            if (!subCategories.Any())
                return NotFound("Bu kateqoriyaya aid alt kateqoriya tapılmadı.");

            var subCategoriesDto = _mapper.Map<IEnumerable<CategoryDto>>(subCategories);

            return Ok(subCategoriesDto);
        }

        // 2. İD-yə görə tək kateqoriya gətir (Alt kateqoriyaları ilə birlikdə)
        [HttpGet("{id}")]
        public async Task<ActionResult<CategoryDto>> GetCategory(int id)
        {
            var category = await _context.Categories
                .Include(c => c.SubCategories)
                .FirstOrDefaultAsync(c => c.Id == id);

            if (category == null)
                return NotFound("Kateqoriya tapılmadı.");

            var categoryDto = _mapper.Map<CategoryDto>(category);

            return Ok(categoryDto);
        }

        // 3. Yeni kateqoriya əlavə et (POST)
        [HttpPost]
        public async Task<ActionResult<CategoryDto>> CreateCategory(CreateCategoryDto dto)
        {
            var category = _mapper.Map<Category>(dto);

            _context.Categories.Add(category);
            await _context.SaveChangesAsync();

            var resultDto = _mapper.Map<CategoryDto>(category);

            return CreatedAtAction(nameof(GetCategory), new { id = category.Id }, resultDto);
        }

        // 4. Kateqoriyanı yenilə (PUT)
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateCategory(int id, UpdateCategoryDto dto)
        {
            if (id != dto.Id)
            {
                return BadRequest("URL-dəki ID ilə göndərilən məlumatın ID-si üst-üstə düşmür.");
            }

            var category = await _context.Categories.FindAsync(id);

            if (category == null)
                return NotFound("Kateqoriya tapılmadı.");

            _mapper.Map(dto, category);

            await _context.SaveChangesAsync();

            return NoContent();
        }

        // 5. Kateqoriyanı sil (DELETE)
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteCategory(int id)
        {
            // Silinəcək kateqoriyanın alt kateqoriyalarının olub-olmadığını yoxlayırıq
            var category = await _context.Categories
                .Include(c => c.SubCategories)
                .FirstOrDefaultAsync(c => c.Id == id);

            if (category == null)
                return NotFound("Kateqoriya tapılmadı.");

            // Əgər alt kateqoriyası varsa, silinməyə icazə vermirik
            if (category.SubCategories.Any())
                return BadRequest("Bu kateqoriyanın alt kateqoriyaları var. Əvvəlcə alt kateqoriyaları silməlisiniz.");

            _context.Categories.Remove(category);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}