using Lab2.DataAccess;
using Microsoft.EntityFrameworkCore;

using var db = new OwnerDbContext();
// Add
var owner = db.Owners.FirstOrDefault() ?? db.Owners.Add(new Owner
{
    Name = "Alex",
    Surname = "Ivanov",
    DriverLicense = "A1234567"
}).Entity;

db.Cars.Add(new Car
{
    Brand = "BMW",
    Model = "320",
    LicensePlate = "AB-2234",
    owner = owner
});
db.SaveChanges();

// Update
var toUpdate = db.Cars.First(c => c.Brand == "BMW");
toUpdate.Model = "320d";
db.SaveChanges();

// Delete
var toDelete = db.Cars.First(c => c.Model == "320d");
db.Cars.Remove(toDelete);
db.SaveChanges();
Console.WriteLine("Add/Update/Delete done.");

// Search
var carsOfAlex = db.Cars
    .Include(c => c.owner)
    .Where(c => c.owner.Name == "Alex")
    .ToList();

foreach (var c in carsOfAlex)
    Console.WriteLine($"{c.ID}: {c.Brand} {c.Model} [{c.LicensePlate}] — {c.owner.Name} {c.owner.Surname}");

var firstBmw = db.Cars.FirstOrDefault(c => c.Brand == "BMW");
Console.WriteLine(firstBmw == null ? "Not found" : $"Found: {firstBmw.Model}");

