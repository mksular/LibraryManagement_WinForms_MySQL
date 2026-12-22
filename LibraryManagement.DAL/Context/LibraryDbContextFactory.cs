using System;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace LibraryManagement.DAL.Context
{
    public class LibraryDbContextFactory : IDesignTimeDbContextFactory<LibraryDbContext>
    {
        public LibraryDbContext CreateDbContext(string[] args)
        {
            var optionsBuilder = new DbContextOptionsBuilder<LibraryDbContext>();
            optionsBuilder.UseMySql(
                LibraryDbContext.DefaultConnectionString,
                new MySqlServerVersion(new Version(8, 0, 36)));

            return new LibraryDbContext(optionsBuilder.Options);
        }
    }
}
