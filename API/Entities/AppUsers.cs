namespace API.Entities;

public class AppUsers
{
    public string Id { get; set; } = Guid.NewGuid().ToString();// here guid generate the new id
    // everytime it give the unique id here NewGuid generate the new id everytime
    public required string DisplayName { get; set; }
    public required string Email { get; set; }

}
// ORM Is object relational mapper it maps the code into the sql commands that update the table
// Sql server doesnot work on cross platform but sqlite work on any operating system
//Sqlite ek chota simple database hota hai jo ek single file me aapna poora data store kar deta hai
// for entityframework we use the nuget package Microsoft.EntityFrameworkCore
// and for migration we need the Microsoft.EntityFrameworkCore.Design
// and for sqlite we need Microsoft.EntityyFrameworkCore.Sqlite (We dont required the 
// Microsoft.EntityFrameworkCore.Sqlite.Core)
