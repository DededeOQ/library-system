using Microsoft.EntityFrameworkCore;

namespace LibrarySystem.API.Data
{
    public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
    {
    }
}
