using _41Demo_EntityFramework.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Text;

namespace _41Demo_EntityFramework.DAL
{
    public class IETDbContext : DbContext
    {
        public DbSet<Emp> emps { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            // A service to read Config file
            //A service to read appsettings.json file
            var builder = new ConfigurationBuilder();

            //D:\2026\DotNet\IET Aug 2026\CSharpDemos\41Demo_EntityFramework\bin\Debug\net10.0
            builder.SetBasePath(Directory.GetCurrentDirectory());

            // Add the JSON file to the configuration and copy appsettings.json file content to the output directory
            builder.AddJsonFile("appsettings.json");

            // Build the configuration
            IConfiguration config = builder.Build();

            optionsBuilder.UseSqlServer(config.GetConnectionString("myConStr"));
        }

    }
}
