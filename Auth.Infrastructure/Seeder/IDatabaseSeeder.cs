namespace Auth.Infrastructure.Seeder;

public interface IDatabaseSeeder
{
    Task SeedEvents();
}