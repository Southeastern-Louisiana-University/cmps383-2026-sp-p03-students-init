using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Selu383.SP26.Api.Features.Auth;
using Selu383.SP26.Api.Features.Locations;
using Selu383.SP26.Api.Features.MenuItems;
using Selu383.SP26.Api.Features.Orders;
using Selu383.SP26.Api.Features.TableReservations;

namespace Selu383.SP26.Api.Data;

public static class SeedHelper
{
    public static async Task MigrateAndSeed(IServiceProvider serviceProvider)
    {
        var dataContext = serviceProvider.GetRequiredService<DataContext>();

        await dataContext.Database.MigrateAsync();

        await AddRoles(serviceProvider);
        await AddUsers(serviceProvider);

        await AddLocations(dataContext);
        await AddMenuItems(dataContext);
        await AddOrdersAndReservations(serviceProvider, dataContext);
    }

    private static async Task AddUsers(IServiceProvider serviceProvider)
    {
        const string defaultPassword = "Password123!";
        var userManager = serviceProvider.GetRequiredService<UserManager<User>>();

        if (userManager.Users.Any())
        {
            return;
        }

        var adminUser = new User
        {
            UserName = "galkadi"
        };
        await userManager.CreateAsync(adminUser, defaultPassword);
        await userManager.AddToRoleAsync(adminUser, RoleNames.Admin);

        var bob = new User
        {
            UserName = "bob"
        };
        await userManager.CreateAsync(bob, defaultPassword);
        await userManager.AddToRoleAsync(bob, RoleNames.User);

        var sue = new User
        {
            UserName = "sue"
        };
        await userManager.CreateAsync(sue, defaultPassword);
        await userManager.AddToRoleAsync(sue, RoleNames.User);
    }

    private static async Task AddRoles(IServiceProvider serviceProvider)
    {
        var roleManager = serviceProvider.GetRequiredService<RoleManager<Role>>();
        if (roleManager.Roles.Any())
        {
            return;
        }
        await roleManager.CreateAsync(new Role
        {
            Name = RoleNames.Admin
        });

        await roleManager.CreateAsync(new Role
        {
            Name = RoleNames.User
        });
    }

    private static async Task AddLocations(DataContext dataContext)
    {
        if (dataContext.Set<Location>().Any())
        {
            return;
        }

        dataContext.Set<Location>().AddRange(
            new Location { Name = "Location 1", Address = "123 Main St", TableCount = 10 },
            new Location { Name = "Location 2", Address = "456 Oak Ave", TableCount = 20 },
            new Location { Name = "Location 3", Address = "789 Pine Ln", TableCount = 15 }
        );

        await dataContext.SaveChangesAsync();
    }

    private static async Task AddMenuItems(DataContext dataContext)
    {
        if (dataContext.Set<MenuItem>().Any())
        {
            return;
        }

        dataContext.Set<MenuItem>().AddRange(
            new MenuItem { Name = "Espresso", Description = "A concentrated coffee drink.", Price = 3.50m, IsAvailable = true },
            new MenuItem { Name = "Latte", Description = "Espresso with steamed milk.", Price = 4.50m, IsAvailable = true },
            new MenuItem { Name = "Cappuccino", Description = "Espresso with frothed milk.", Price = 4.50m, IsAvailable = true },
            new MenuItem { Name = "Croissant", Description = "Flaky French pastry.", Price = 2.75m, IsAvailable = true },
            new MenuItem { Name = "Blueberry Muffin", Description = "Freshly baked muffin with blueberries.", Price = 3.25m, IsAvailable = true }
        );

        await dataContext.SaveChangesAsync();
    }

    private static async Task AddOrdersAndReservations(IServiceProvider serviceProvider, DataContext dataContext)
    {
        if (dataContext.Set<Order>().Any() || dataContext.Set<TableReservation>().Any())
        {
            return;
        }

        var userManager = serviceProvider.GetRequiredService<UserManager<User>>();
        var bob = await userManager.FindByNameAsync("bob");
        var location1 = await dataContext.Set<Location>().FirstOrDefaultAsync();
        var espresso = await dataContext.Set<MenuItem>().FirstOrDefaultAsync(x => x.Name == "Espresso");

        if (bob != null && location1 != null && espresso != null)
        {
            var order = new Order
            {
                CustomerId = bob.Id,
                LocationId = location1.Id,
                OrderDate = DateTimeOffset.Now.AddHours(-1),
                Status = OrderStatus.Completed,
                TotalAmount = espresso.Price,
                OrderItems = new List<OrderItem>
                {
                    new OrderItem
                    {
                        MenuItemId = espresso.Id,
                        Quantity = 1,
                        PriceAtTimeOfOrder = espresso.Price
                    }
                }
            };
            dataContext.Set<Order>().Add(order);

            var reservation = new TableReservation
            {
                CustomerId = bob.Id,
                LocationId = location1.Id,
                ReservationTime = DateTimeOffset.Now.AddDays(1),
                GuestCount = 2,
                Status = ReservationStatus.Confirmed
            };
            dataContext.Set<TableReservation>().Add(reservation);

            await dataContext.SaveChangesAsync();
        }
    }
}
