using AutoDealership.Api.Models;

namespace AutoDealership.Api.Data;

public static class DbInitializer
{
    public static void Seed(AppDbContext db)
    {
        if (db.Cars.Any()) return;

        var now = DateTime.Now;

        var cars = new List<Car>
        {
            new() { Vin = "XTA21099021234561", Brand = "Lada",       Model = "Vesta",   Year = 2023, Color = "белый",    CarClass = "седан",     Price = 1_850_000, ArrivalDate = now.AddMonths(-2),   InStock = true },
            new() { Vin = "XTA21099021234562", Brand = "Lada",       Model = "Granta",  Year = 2022, Color = "серый",    CarClass = "седан",     Price = 1_150_000, ArrivalDate = now.AddYears(-2),   InStock = true },
            new() { Vin = "WBA00000000000001", Brand = "BMW",        Model = "X5",      Year = 2024, Color = "чёрный",   CarClass = "кроссовер", Price = 9_900_000, ArrivalDate = now.AddMonths(-1),   InStock = true },
            new() { Vin = "WBA00000000000002", Brand = "BMW",        Model = "320i",    Year = 2023, Color = "синий",    CarClass = "седан",     Price = 5_400_000, ArrivalDate = now.AddMonths(-14),  InStock = true },
            new() { Vin = "JMZ00000000000001", Brand = "Mazda",      Model = "CX-5",    Year = 2023, Color = "красный",  CarClass = "кроссовер", Price = 4_200_000, ArrivalDate = now.AddMonths(-3),   InStock = true },
            new() { Vin = "JMZ00000000000002", Brand = "Mazda",      Model = "6",       Year = 2022, Color = "серый",    CarClass = "седан",     Price = 3_100_000, ArrivalDate = now.AddMonths(-13),  InStock = true },
            new() { Vin = "KMH00000000000001", Brand = "Hyundai",    Model = "Tucson",  Year = 2024, Color = "белый",    CarClass = "кроссовер", Price = 3_700_000, ArrivalDate = now.AddMonths(-5),   InStock = true },
            new() { Vin = "KMH00000000000002", Brand = "Hyundai",    Model = "Solaris", Year = 2023, Color = "серебро",  CarClass = "седан",     Price = 2_100_000, ArrivalDate = now.AddMonths(-8),   InStock = false },
            new() { Vin = "WVW00000000000001", Brand = "Volkswagen", Model = "Tiguan",  Year = 2023, Color = "чёрный",   CarClass = "кроссовер", Price = 3_950_000, ArrivalDate = now.AddMonths(-4),   InStock = false },
            new() { Vin = "WVW00000000000002", Brand = "Volkswagen", Model = "Polo",    Year = 2022, Color = "синий",    CarClass = "седан",     Price = 1_950_000, ArrivalDate = now.AddYears(-2),   InStock = true },
        };
        db.Cars.AddRange(cars);

        var customers = new List<Customer>
        {
            new() { LastName = "Иванов",    FirstName = "Пётр",    MiddleName = "Сергеевич",  Phone = "+7-900-111-22-33", Email = "ivanov@mail.ru" },
            new() { LastName = "Петрова",   FirstName = "Анна",    MiddleName = "Игоревна",   Phone = "+7-900-222-33-44", Email = "petrova@mail.ru" },
            new() { LastName = "Сидоров",   FirstName = "Алексей", MiddleName = "Викторович", Phone = "+7-900-333-44-55", Email = "sidorov@mail.ru" },
            new() { LastName = "Кузнецова", FirstName = "Мария",   MiddleName = "Олеговна",   Phone = "+7-900-444-55-66", Email = "kuznetsova@mail.ru" },
        };
        db.Customers.AddRange(customers);

        var sellers = new List<Seller>
        {
            new() { LastName = "Смирнов", FirstName = "Дмитрий", Position = "Старший менеджер", Phone = "+7-901-100-20-30" },
            new() { LastName = "Волкова", FirstName = "Елена",   Position = "Менеджер",         Phone = "+7-901-200-30-40" },
            new() { LastName = "Никитин", FirstName = "Игорь",   Position = "Менеджер",         Phone = "+7-901-300-40-50" },
        };
        db.Sellers.AddRange(sellers);
        db.SaveChanges();

        db.Sales.AddRange(
            new Sale { CarId = cars[1].Id, CustomerId = customers[0].Id, SellerId = sellers[0].Id, SaleDate = now.AddDays(-40), Amount = 1_150_000 },
            new Sale { CarId = cars[2].Id, CustomerId = customers[1].Id, SellerId = sellers[0].Id, SaleDate = now.AddDays(-10), Amount = 9_900_000 },
            new Sale { CarId = cars[5].Id, CustomerId = customers[2].Id, SellerId = sellers[1].Id, SaleDate = now.AddDays(-5), Amount = 3_100_000 },
            new Sale { CarId = cars[3].Id, CustomerId = customers[1].Id, SellerId = sellers[1].Id, SaleDate = now.AddDays(-20), Amount = 5_400_000 },
            new Sale { CarId = cars[7].Id, CustomerId = customers[3].Id, SellerId = sellers[2].Id, SaleDate = now.AddDays(-2), Amount = 2_100_000 },
            new Sale { CarId = cars[9].Id, CustomerId = customers[0].Id, SellerId = sellers[2].Id, SaleDate = now.AddDays(-60), Amount = 1_950_000 }
        );
        db.SaveChanges();
    }
}