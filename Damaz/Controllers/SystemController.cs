using Damaz.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;
// Öz layihənin ad məkanını (namespace) bura daxil et, məsələn:
// using Damaz.Data; 

namespace Damaz.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SystemController : ControllerBase
    {
        // DİQQƏT: 'AppDbContext' yerinə öz DbContext adını yaz (məs: DamazDbContext)
        private readonly HeyvanAlqiSatqisiContext _context;

        public SystemController(HeyvanAlqiSatqisiContext context)
        {
            _context = context;
        }

        [HttpDelete("clear-database")]
        public async Task<IActionResult> ClearDatabase()
        {
            // Bütün cədvəlləri təmizləyən və ID-ləri sıfırlayan kompleks SQL skripti
            var sql = @"
                -- 1. Bütün xarici açarları (Foreign Keys) müvəqqəti söndürürük
                EXEC sp_MSForEachTable 'ALTER TABLE ? NOCHECK CONSTRAINT ALL';

                -- 2. Miqrasiya tarixçəsindən (__EFMigrationsHistory) başqa bütün cədvəlləri təmizləyirik
                EXEC sp_MSForEachTable '
                    IF ''?'' NOT LIKE ''%__EFMigrationsHistory%''
                    BEGIN
                        DELETE FROM ?;
                    END';

                -- 3. Bütün ID-ləri (Identity) yenidən 1-dən başlamaq üçün sıfırlayırıq
                EXEC sp_MSForEachTable '
                    IF ''?'' NOT LIKE ''%__EFMigrationsHistory%'' AND OBJECTPROPERTY(OBJECT_ID(''?''), ''TableHasIdentity'') = 1
                    BEGIN
                        DBCC CHECKIDENT (''?'', RESEED, 0);
                    END';

                -- 4. Xarici açarları yenidən aktiv edirik
                EXEC sp_MSForEachTable 'ALTER TABLE ? WITH CHECK CHECK CONSTRAINT ALL';
            ";

            // Skripti asinxron olaraq bazada icra edirik
            await _context.Database.ExecuteSqlRawAsync(sql);

            return Ok(new { message = "Bütün cədvəllər uğurla təmizləndi və ID-lər sıfırlandı! Baza tamamilə təmizdir." });
        }
    }
}