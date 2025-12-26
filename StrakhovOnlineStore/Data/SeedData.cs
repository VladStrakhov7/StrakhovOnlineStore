using Microsoft.AspNetCore.Identity;
using StrakhovOnlineStore.Models;

namespace StrakhovOnlineStore.Data
{
    public static class SeedData
    {
        public static void Initialize(ApplicationDbContext context, UserManager<IdentityUser> userManager, RoleManager<IdentityRole> roleManager)
        {
            // Создание ролей
            if (!roleManager.RoleExistsAsync("Admin").Result)
            {
                roleManager.CreateAsync(new IdentityRole("Admin")).Wait();
            }

            // Создание администратора
            if (userManager.FindByEmailAsync("admin@store.com").Result == null)
            {
                var adminUser = new IdentityUser
                {
                    UserName = "admin@store.com",
                    Email = "admin@store.com",
                    EmailConfirmed = true
                };
                var result = userManager.CreateAsync(adminUser, "admin123").Result;
                if (result.Succeeded)
                {
                    userManager.AddToRoleAsync(adminUser, "Admin").Wait();
                }
            }

            // Создание категорий
            if (!context.Categories.Any())
            {
                var categories = new[]
                {
                    new Category { Name = "Электроника" },
                    new Category { Name = "Одежда" },
                    new Category { Name = "Книги" },
                    new Category { Name = "Дом и сад" }
                };
                context.Categories.AddRange(categories);
                context.SaveChanges();
            }

            // Создание товаров
            if (!context.Products.Any())
            {
                var electronics = context.Categories.First(c => c.Name == "Электроника");
                var clothes = context.Categories.First(c => c.Name == "Одежда");
                var books = context.Categories.First(c => c.Name == "Книги");
                var home = context.Categories.First(c => c.Name == "Дом и сад");

                var products = new[]
                {
                    new Product { Name = "Смартфон", Description = "Современный смартфон с отличной камерой", Price = 25000, CategoryId = electronics.Id, Stock = 10, ImageUrl = "/images/placeholder-product.jpg" },
                    new Product { Name = "Ноутбук", Description = "Мощный ноутбук для работы и игр", Price = 55000, CategoryId = electronics.Id, Stock = 5, ImageUrl = "/images/placeholder-product.jpg" },
                    new Product { Name = "Наушники", Description = "Беспроводные наушники с шумоподавлением", Price = 5000, CategoryId = electronics.Id, Stock = 20, ImageUrl = "/images/placeholder-product.jpg" },
                    new Product { Name = "Футболка", Description = "Хлопковая футболка", Price = 1500, CategoryId = clothes.Id, Stock = 50, ImageUrl = "/images/placeholder-product.jpg" },
                    new Product { Name = "Джинсы", Description = "Классические джинсы", Price = 3000, CategoryId = clothes.Id, Stock = 30, ImageUrl = "/images/placeholder-product.jpg" },
                    new Product { Name = "Программирование на C#", Description = "Учебник по программированию", Price = 2000, CategoryId = books.Id, Stock = 15, ImageUrl = "/images/placeholder-product.jpg" },
                    new Product { Name = "ASP.NET Core", Description = "Руководство по ASP.NET Core", Price = 2500, CategoryId = books.Id, Stock = 12, ImageUrl = "/images/placeholder-product.jpg" },
                    new Product { Name = "Горшок для цветов", Description = "Керамический горшок", Price = 800, CategoryId = home.Id, Stock = 40, ImageUrl = "/images/placeholder-product.jpg" },
                    new Product { Name = "Лампа", Description = "Настольная лампа", Price = 1200, CategoryId = home.Id, Stock = 25, ImageUrl = "/images/placeholder-product.jpg" },
                    new Product { Name = "Планшет", Description = "Планшет для работы и развлечений", Price = 18000, CategoryId = electronics.Id, Stock = 8, ImageUrl = "/images/placeholder-product.jpg" }
                };
                context.Products.AddRange(products);
                context.SaveChanges();
            }
        }
    }
}

