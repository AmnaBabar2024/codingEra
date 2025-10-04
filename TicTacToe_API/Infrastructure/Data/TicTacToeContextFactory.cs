using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Data
{
    public class TicTacToeContextFactory : IDesignTimeDbContextFactory<TicTacToeContext>
    {
        public TicTacToeContext CreateDbContext(string[] args)
        {
            var optionsBuilder = new DbContextOptionsBuilder<TicTacToeContext>();

            var connectionString = "Data Source=(localdb)\\MSSQLLocalDB;Initial Catalog=TicTacToeDb;Integrated Security=True;";
            optionsBuilder.UseSqlServer(connectionString);

            return new TicTacToeContext(optionsBuilder.Options);
        }
    }
}
