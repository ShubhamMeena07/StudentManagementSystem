using System;
using System.IO;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;

namespace StudentManagementSystem.Data
{
    // Design-time factory for EF Core tools (migrations, update-database, etc.).
    // This allows the tools to create an AppDbContext when they can't obtain
    // one from the application's service provider.
    public class AppDbContextFactory : IDesignTimeDbContextFactory<AppDbContext>
    {
        public AppDbContext CreateDbContext(string[] args)
        {
            // Try to find appsettings.json in the current directory
            var basePath = Directory.GetCurrentDirectory();

            IConfigurationRoot? config = null;
            try
            {
                config = new ConfigurationBuilder()
                    .SetBasePath(basePath)
                    .AddJsonFile("appsettings.json", optional: true, reloadOnChange: false)
                    .AddEnvironmentVariables()
                    .Build();
            }
            catch (Exception)
            {
                // Ignore configuration load errors (malformed JSON, inaccessible file, etc.)
                // and fall back to the default connection string below so migrations can run.
                config = null;
            }

            // Expect a connection string named "DefaultConnection". If not found or
            // configuration failed to load, fall back to a sensible localdb connection
            // so migrations can run.
            var connectionString = config?.GetConnectionString("DefaultConnection")
                                   ?? "Server=(localdb)\\mssqllocaldb;Database=StudentManagementSystemDb;Trusted_Connection=True;";

            var optionsBuilder = new DbContextOptionsBuilder<AppDbContext>();
            optionsBuilder.UseSqlServer(connectionString);

            return new AppDbContext(optionsBuilder.Options);
        }
    }
}
