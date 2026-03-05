using Microsoft.Data.Sqlite;
using AuthDemo.Api.Models;

namespace AuthDemo.Api.Services
{
    public class IdentityService
    {
        private readonly string _connectionString;

        public IdentityService(IConfiguration config)
        {
            _connectionString = config.GetConnectionString("DefaultConnection")
                                ?? "Data Source=local_auth.db";
        }

        public async Task<AppUser?> GetUserByEmailAsync(string email)
        {
            using var connection = new SqliteConnection(_connectionString);
            await connection.OpenAsync();

            using var command = connection.CreateCommand();
            command.CommandText = "SELECT Id, Email, FirstName, LastName FROM UsersTable WHERE Email = @email";
            command.Parameters.AddWithValue("@email", email);

            using var reader = await command.ExecuteReaderAsync();
            if (await reader.ReadAsync())
            {
                return new AppUser
                {
                    Id = reader.GetString(0),
                    Email = reader.GetString(1),
                    FirstName = reader.IsDBNull(2) ? "" : reader.GetString(2),
                    LastName = reader.IsDBNull(3) ? "" : reader.GetString(3)
                };
            }
            return null;
        }
    }
}
