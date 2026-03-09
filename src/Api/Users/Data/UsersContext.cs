using Api.Domain.Users;
using Microsoft.EntityFrameworkCore;

namespace Api.SharedKernel.Data;

public partial class DataContext
{
    public DbSet<User> Users { get; set; } = null!;
}
