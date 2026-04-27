using CrudoperationWithDI.Model;
using Microsoft.EntityFrameworkCore;

namespace CrudoperationWithDI
{
    public class ApplicationDbContext:DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }
        public DbSet<Product> Products { get; set; }
    }
}

//ApplicationDbContext class is the bridge between the appplication and the database.
//It is responsible for managing the connection to the database,
//tracking changes to entities,
//and providing methods for querying and saving data

//. By using Entity Framework Core,
//we can easily perform CRUD operations on the Product entity
//without having to write raw SQL queries.
//The ApplicationDbContext class allows us
//to interact with the database in an object-oriented way,
//making it easier to work with our data and maintain a clean separation of concerns in our application.