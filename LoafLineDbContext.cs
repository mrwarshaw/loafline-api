using Microsoft.EntityFrameworkCore;

public class LoaflineDbContext(DbContextOptions<LoaflineDbContext> options) : DbContext(options)
{
    public DbSet<User> Users => Set<User>();
    public DbSet<LoafType> LoafTypes => Set<LoafType>();
    public DbSet<Loaf> Loaves => Set<Loaf>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.HasDefaultSchema("app");
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(LoaflineDbContext).Assembly);
        base.OnModelCreating(modelBuilder);
    }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder
            .UseAsyncSeeding(async (context, _, cancellationToken) =>
            {
                var sampleUser = await context.Set<User>().FirstOrDefaultAsync(b => b.Email == "thewarshaw@gmail.com");
                if (sampleUser == null)
                {
                    sampleUser = User.Create("Brian", "Warshaw", "thewarshaw@gmail.com");
                    await context.Set<User>().AddAsync(sampleUser);
                    await context.SaveChangesAsync();
                }
            })
            .UseSeeding((context, _) =>
            {
                var sampleUser = context.Set<User>().FirstOrDefault(b => b.Email == "thewarshaw@gmail.com");
                if (sampleUser == null)
                {
                    sampleUser = User.Create("Brian", "Warshaw", "thewarshaw@gmail.com");
                    context.Set<User>().Add(sampleUser);
                    context.SaveChanges();
                }
            });
    }
}