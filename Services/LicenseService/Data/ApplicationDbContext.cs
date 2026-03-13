using LicenseService.API.Model;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;


public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public DbSet<License> Licenses { get; set; }
}