using Microsoft.EntityFrameworkCore;
using Restore.Entities;

namespace Restore.Data
{
    public class DbInitializer
    {
        public static void InitDb(WebApplication app)
        {
            using var scope = app.Services.CreateScope();

            var context = scope.ServiceProvider.GetRequiredService<StoreContext>()
                ?? throw new InvalidOperationException("Failed to etrieve store context");

            SeedData(context);
        }

        private static void SeedData(StoreContext context)  
        {
            context.Database.Migrate();
            if (context.Products.Any()) return;

            var products = new List<Product>
{
    new() { Name = "Boot Angular 1", Description = "Angular style boots", Price = 19999, PictureUrl = "images/products/boot-ang1.png", Brand = "Angular", Type = "Boot", QuantityInStock = 10 },
    new() { Name = "Boot Angular 2", Description = "Angular style boots", Price = 20999, PictureUrl = "images/products/boot-ang2.png", Brand = "Angular", Type = "Boot", QuantityInStock = 12 },
    new() { Name = "Boot Core 1", Description = "Core performance boots", Price = 21999, PictureUrl = "images/products/boot-core1.png", Brand = "Core", Type = "Boot", QuantityInStock = 15 },
    new() { Name = "Boot Core 2", Description = "Core performance boots", Price = 22999, PictureUrl = "images/products/boot-core2.png", Brand = "Core", Type = "Boot", QuantityInStock = 18 },
    new() { Name = "Boot Redis 1", Description = "Redis fast boots", Price = 23999, PictureUrl = "images/products/boot-redis1.png", Brand = "Redis", Type = "Boot", QuantityInStock = 20 },

    new() { Name = "Glove Code 1", Description = "High performance code gloves", Price = 9999, PictureUrl = "images/products/glove-code1.png", Brand = "Code", Type = "Glove", QuantityInStock = 25 },
    new() { Name = "Glove Code 2", Description = "Reliable code gloves", Price = 10999, PictureUrl = "images/products/glove-code2.png", Brand = "Code", Type = "Glove", QuantityInStock = 30 },
    new() { Name = "Glove React 1", Description = "Stylish react gloves", Price = 9499, PictureUrl = "images/products/glove-react1.png", Brand = "React", Type = "Glove", QuantityInStock = 28 },
    new() { Name = "Glove React 2", Description = "Durable react gloves", Price = 10499, PictureUrl = "images/products/glove-react2.png", Brand = "React", Type = "Glove", QuantityInStock = 35 },

    new() { Name = "Hat Core 1", Description = "Classic core cap", Price = 4599, PictureUrl = "images/products/hat-core1.png", Brand = "Core", Type = "Hat", QuantityInStock = 22 },
    new() { Name = "Hat React 1", Description = "React beanie", Price = 4999, PictureUrl = "images/products/hat-react1.png", Brand = "React", Type = "Hat", QuantityInStock = 20 },
    new() { Name = "Hat React 2", Description = "Flat react cap", Price = 5199, PictureUrl = "images/products/hat-react2.png", Brand = "React", Type = "Hat", QuantityInStock = 18 },

    new() { Name = "Snowboard Angular 1", Description = "Angular style snowboard", Price = 32000, PictureUrl = "images/products/sb-ang1.png", Brand = "Angular", Type = "Snowboard", QuantityInStock = 10 },
    new() { Name = "Snowboard Angular 2", Description = "Modern angular board", Price = 33000, PictureUrl = "images/products/sb-ang2.png", Brand = "Angular", Type = "Snowboard", QuantityInStock = 10 },
    new() { Name = "Snowboard Core 1", Description = "Core performance snowboard", Price = 34000, PictureUrl = "images/products/sb-core1.png", Brand = "Core", Type = "Snowboard", QuantityInStock = 12 },
    new() { Name = "Snowboard Core 2", Description = "Core dual set", Price = 36000, PictureUrl = "images/products/sb-core2.png", Brand = "Core", Type = "Snowboard", QuantityInStock = 8 },
    new() { Name = "Snowboard React 1", Description = "React blue snowboard", Price = 35500, PictureUrl = "images/products/sb-react1.png", Brand = "React", Type = "Snowboard", QuantityInStock = 11 },
    new() { Name = "Snowboard TypeScript 1", Description = "TS styled snowboard", Price = 37000, PictureUrl = "images/products/sb-ts1.png", Brand = "TypeScript", Type = "Snowboard", QuantityInStock = 9 }
};


            context.Products.AddRange(products);
            context.SaveChanges();
        }
    }
}
