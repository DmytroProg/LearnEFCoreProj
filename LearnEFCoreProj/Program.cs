using LearnEFCoreProj.DAL;
using LearnEFCoreProj.DAL.Repositories;
using LearnEFCoreProj.Services;
using Microsoft.EntityFrameworkCore;

string connectionString = "";

var optionsBuilder = new DbContextOptionsBuilder<DataContext>()
    .UseSqlServer(connectionString);

var context = new DataContext(optionsBuilder.Options);

var repository = new ProductRepository(context);

var service = new ProductService(repository, context);

