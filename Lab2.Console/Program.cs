using Lab2.DataAccess;

Console.WriteLine("Resetting and seeding OwnerDb...");

using (var db = new OwnerDbContext())
{

    db.Database.EnsureDeleted();
    db.Database.EnsureCreated();



    var owner1 = new Owner
    {
        Name = "Alex",
        Surname = "Ivanov",
        DriverLicense = "A1234567"
    };

    var owner2 = new Owner
    {
        Name = "Ian",
        Surname = "Mezis",
        DriverLicense = "A2222227"
    };

    db.Owners.AddRange(owner1, owner2);


    var car1 = new Car
    {
        Brand = "BMW",
        Model = "320",
        LicensePlate = "AB-2234",
        owner = owner1
    };

    var car2 = new Car
    {
        Brand = "Mercedes",
        Model = "325",
        LicensePlate = "AB-23334",
        owner = owner2
    };

    db.Cars.AddRange(car1, car2);

    db.SaveChanges();

    Console.WriteLine("Seed done.");
    Console.WriteLine($"Owners: {db.Owners.Count()}, Cars: {db.Cars.Count()}");
}
