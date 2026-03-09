using Microsoft.EntityFrameworkCore;

namespace Api.SharedKernel.Data;

public partial class DataContext(DbContextOptions<DataContext> options) : DbContext(options)
{
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(
            typeof(DataContext).Assembly,
            type => type.Name.EndsWith("EntityConfiguration"));
        base.OnModelCreating(modelBuilder);
    }
}
