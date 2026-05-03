// Program.cs is the entry point of the application 
using API.Data;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);// this is the starting point 
// of creating the web app it mean that I have started creating the new web apps

// here builder is a kind of object ,which act like the setup box of creating the app  it means ke hum database se connect kar rhe hai
//service add kar rhe hai , app ko configure kar rhe hai , middleware set kar rhe hai

// Webapplication.CreateBuilder(args ) it means ke ek builder banao jo app ko configure kar sake

// Add Services to the controllers
builder.Services.AddControllers();
//Add AppDbContext to dbContext
builder.Services.AddDbContext<AppDbContext>(opt =>
{
    opt.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection"));
});
// builder.Services a kind of dependency injection hota hai jaha hum aapne services ko
// register karte hai
//AddDbContext<AppDbContext> yaha hum aapna database context  register kar rhe hai
// opt=> yeh ek configuration setting hai jaha dekhate hai ke kaise database connect karna hai
// opt.UseSqlite means ke hume sqlite database use karna hai
// builder.Configuration.GetConnectionString means ke jo connetion string hai usse humne 
// appSettings.json me likh rakhe hai  and wo DefaultConnection ke name se hai

var app = builder.Build(); // iska means ke jo bhi humne builder me setup kara hai
// usse use karke app bana do

// Configure the http request pipeline
app.MapControllers();// iska means hai ke controller ko  map ya activate karna taki wo incoming request handle kar sake
app.Run();
// it is essential that our project should have dotnet-ef for  our migration if we are using
// code first appraoch otherwise we could do the migration as dotnet-ef is used for database related operation
// here  if we will not use this then we  cannot run the migration i.e no table will be created based on 
// the datamodel but otherwise apart from the  database everything will work fine

// migrations means ke database me jo bhi hua hai changes ya kuch usse track karna 

// agar hume starting me migration add karne hai toh uske liye hum aise karte hai
// dotnet ef migrations add InitialCreate -o Data/Migrations
// iska means hai ke migration add hoge jo  ke name hoga InitialCreate inside the Data
// Folder and inside the Migrations folder
// dotnet ef migrations remove yeh migration ko remove karne ke kaam aata hai
// YAHA -o means ke output directoty means ke migration folder yaha save hoge
// -o means ke hum khud decide kar rhe hai ke file kaha save hoge

// the one migration file which is created have two method up and down , up means that the 
// inside the database  the table will be created and down means that the table will be dropped

// dotnet ef database update  
// this command means ke jo tumne migration bananye hai usse database me update karo ab
// dotnet ef migrations add Initial -o Data/Migrations isse kya hai ke bas migration bane hai 
// database me kuch bhi add nhi hua hai abhi

// dotnet run vs dotnet watch
// if we use dotnet run then every time we make changes in our code we manually have to run the project
// by doing dotnet run , but with the dotnet watch we write the command once and when we complete it
// then after saving the file the project will restart and will run on its own

// dotnet new gitignore create the gitignore file
//git remote add origin https://github.com/Nandiniar/dating-app.git this command means ke mere local project ko
// github ke iss repository se connect kar do

// git remote means bhar wala repo jo github pe hai
// add means naya connection add karo
// publish branch pe click karne se humara remote setup and push dono hota hai