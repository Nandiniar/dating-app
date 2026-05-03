using System;
using API.Entities;
using Microsoft.EntityFrameworkCore;

namespace API.Data;

//DbContext is  a core class in Entity FrameWork Core which act as a connector or bridge between the
// database and the app
public class AppDbContext(DbContextOptions options) : DbContext(options)
// DbContextOptions ke andar Database type hota hai ,Connection String hote hai,Logging enable/disable,
//lazy loading etc
{

    public DbSet<AppUsers> Users { get; set; } // here this users represent the name of the table in a database and 
                                               // AppUsers is the name  of the class which we have created and on the basis of this class only
                                               // Users table will be created
                                               // Here DbSet means the collection of data



}
