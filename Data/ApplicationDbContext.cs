using MedicalInventorySystem.Models;
using Microsoft.EntityFrameworkCore;

namespace MedicalInventorySystem.Data;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }
    public DbSet<Medicine> Medicines => Set<Medicine>();
}
