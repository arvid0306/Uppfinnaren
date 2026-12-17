using System;
using Microsoft.EntityFrameworkCore;

namespace Uppfinnaren.Models;

public class AppDbContext : DbContext
{

    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
        this.Database.EnsureCreated();
    }

    public DbSet<Product> Products { get; set; } = null!;

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Product>().HasData(
            new Product { Name = "Ekpall", Description = "Detta är en ekpall gjord av björk. Väldigt unikt!", ProductId = "ekpall", Category = "Chair" },
            new Product { Name = "Björkbord", Description = "Detta är ett bord gjort av björk.", ProductId = "bjorkbord", Category = "Table" },
            new Product { Name = "Körsbärsstol", Description = "Detta är en körsbärsstol gjord av körsbärsträd. Luktar cherry!", ProductId = "korsbarsstol", Category = "Chair" },
            new Product { Name = "Bokbok", Description = "Detta är en bok gjord av bok. Förvirrande va?", ProductId = "bokbok", Category = "Other" },
            new Product { Name = "Bänk", Description = "Detta är en bänk gjord av tre stockar.", ProductId = "bank", Category = "Chair" },
            new Product { Name = "Byrå", Description = "Detta är en byrå gjord av en gammal tall.", ProductId = "byra", Category = "Storage" },
            new Product { Name = "Kulmaskin", Description = "Detta är en lite manick som transporterar kulor.", ProductId = "marble", Category = "Other" },
            new Product { Name = "Lampa", Description = "Detta är en lampa jag gjort av en gammal ek.", ProductId = "lampa", Category = "Other" },
            new Product { Name = "Ullstol", Description = "Stol med ulldyna.", ProductId = "ullstol", Category = "Chair" },
            new Product { Name = "Hylla", Description = "Denna hylla är väldigt praktisk.", ProductId = "hylla", Category = "Storage" },
            new Product { Name = "Rutiskt träbord", Description = "Rustikt träbord med metallben.", ProductId = "rustik", Category = "Table" },
            new Product { Name = "Almbord", Description = "Okantat almbord med metallben.", ProductId = "almbord", Category = "Table" },
            new Product { Name = "Fällbart bord", Description = "Ihopfällbart bord.", ProductId = "fallbartbord", Category = "Table" },
            new Product { Name = "Bestickhållare", Description = "Bestickhållare i trä med tillhörande lock.", ProductId = "bestickhallare", Category = "Storage" },
            new Product { Name = "Kaffefilterhållare", Description = "En hållare för kaffefilter.", ProductId = "kaffefilterhallare", Category = "Storage" },
            new Product { Name = "Träskål", Description = "En skål gjord i trä.", ProductId = "traskal", Category = "Other" }
        );
    }
}
