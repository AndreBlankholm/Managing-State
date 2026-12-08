using Microsoft.EntityFrameworkCore;

namespace ServerAPI.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
}
