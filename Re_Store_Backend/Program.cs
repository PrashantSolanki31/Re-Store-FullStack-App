    using MediatR;
    using Microsoft.EntityFrameworkCore;
    using Restore.Data;

    var builder = WebApplication.CreateBuilder(args);

    // Add services
    builder.Services.AddDbContext<StoreContext>(opt =>
    {
        opt.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection"));
    });

    builder.Services.AddControllers();
    builder.Services.AddEndpointsApiExplorer();
    builder.Services.AddSwaggerGen();
    builder.Services.AddCors();
    var app = builder.Build();




// Middleware
app.UseCors(opt =>
    {
        opt.AllowAnyHeader().
        AllowAnyMethod().
        WithOrigins("https://localhost:3001");

    });
    app.UseSwagger();
    app.UseSwaggerUI();
app.UseStaticFiles();

app.MapControllers();

    DbInitializer.InitDb(app);

    app.Run();
