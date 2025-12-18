using API.Digital.Domain.Entities;
using API.Digital.Infrastructure.Database;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace API.Digital.Testes.Fixtures
{
    public class DataBaseFixture
    {
        private const string _connectionString = @"Host=localhost;Database=postgres;Username=postgres;Password=root";

        private static object _lock = new object();
        private static bool _databaseInitialize;

        public DataBaseFixture()
        {
            lock (_lock)
            {
                if (!_databaseInitialize)
                { 
                    using var context = CreateContext();
                    //context.Database.EnsureDeleted();
                    context.Database.EnsureCreated();
                    context.SaveChanges();
                }
            }
        }
        public AppDbContext CreateContext()
        {
            return new AppDbContext(new DbContextOptionsBuilder<AppDbContext>().UseNpgsql(_connectionString).Options);
        }
    }
}
