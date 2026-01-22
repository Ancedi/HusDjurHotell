using HusDjurHotellet.Data;
using HusDjurHotellet.Models;
using Microsoft.EntityFrameworkCore.Diagnostics;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HusDjurHotellet.Services
{
    public class PetService
    {
        public static async Task ListPetsAsync()
        {
            using var db = new ApplicationContext();
            var pets = await db.Pets.AsNoTracking()
                .OrderBy(x => x.CheckInDate)
                .ToListAsync();
            Console.WriteLine("Pet Guest List:");
            if (!pets.Any())
            {
                Console.WriteLine("Empty");
                return;
            }
            else
            {
                Console.WriteLine("ID | Name | Type | Owner | Check-In Date | Checked Out");
                foreach (var pet in pets)
                {
                    Console.WriteLine($"{pet.Id} - {pet.Name} - {pet.Type} - {pet.Owner?.Name} - {pet.CheckInDate} - {pet.IsCheckedOut}");
                }
            }
        }
        
        public static async Task AddPetAsync()
        {
            using var db = new ApplicationContext();
            await using var transaction = await db.Database.BeginTransactionAsync();

            try
            {
                var pets = await db.Pets.ToListAsync();

                Console.Write("Owner: ");
                string ownerName = Console.ReadLine() ?? string.Empty;
                if (string.IsNullOrEmpty(ownerName))
                    throw new ArgumentException("Owner's name is required.");

                var owner = new Owner
                {
                    Name = ownerName,
                };
                db.Owners.Add(owner);

                Console.Write("Staying Pets: ");
                if (!int.TryParse(Console.ReadLine(), out var numberOfPets))
                    throw new ArgumentException("Number of pets staying is required.");

                for (int i = 0; i < numberOfPets; i++)
                {
                    Console.Write("Name: ");
                    string name = Console.ReadLine() ?? string.Empty;
                    if (string.IsNullOrEmpty(name))
                        throw new ArgumentException("Pet's name is requierd.");

                    Console.Write("Type: ");
                    string type = Console.ReadLine() ?? string.Empty;
                    if (string.IsNullOrEmpty(type))
                        throw new ArgumentException("Pet type is required.");

                    var pet = new Pet
                    {
                        Name = name,
                        Type = type,
                        CheckInDate = DateTime.UtcNow,
                        IsCheckedOut = false,
                        Owner = owner,
                    };
                    db.Pets.Add(pet);
                }

                try
                {
                    await db.SaveChangesAsync();
                    await transaction.CommitAsync();
                    Console.WriteLine(numberOfPets == 1 ? "Pet added" : $"{numberOfPets} pets added");
                }
                catch (DbUpdateException exception)
                {
                    Console.WriteLine(exception.Message);
                }
            }
            catch (DbUpdateException exception)
            {
                Console.WriteLine(exception.Message);
                await transaction.RollbackAsync();
            }
        }

        public static async Task UpdatePetAsync(int id)
        {
            using var db = new ApplicationContext();
            await using var transaction = db.Database.BeginTransaction();

            try
            {
                await ListPetsAsync();

                Console.Write("Enter Pet ID: ");
                var pets = await db.Pets.FirstOrDefaultAsync(x => x.Id == id);
                if (pets == null)
                {
                    Console.WriteLine("Pet not found");
                    return;
                }

                Console.WriteLine("1. Check In");
                Console.WriteLine("2. Check Out");
                var option = Console.ReadLine()?.ToLower();
                switch (option)
                {
                    case "1":
                        pets.CheckInDate = DateTime.UtcNow;
                        break;
                    case "check in":
                        pets.CheckInDate = DateTime.UtcNow;
                        break;
                    case "2":
                        pets.IsCheckedOut = true;
                        break;
                    case "check out":
                        pets.IsCheckedOut = true;
                        break;
                    default:
                        Console.WriteLine("Invalid Input or Option.");
                        break;
                }

                try
                {
                    await db.SaveChangesAsync();
                    Console.WriteLine("Pet Guest Updated");
                }
                catch (DbUpdateException exception)
                {
                    Console.WriteLine(exception.Message);
                }
            }
            catch (DbUpdateException exception)
            {
                Console.WriteLine(exception.Message);
                await transaction.RollbackAsync();
            }

        }


        public static async Task DeletePetAsync(int id)
        {
            using var db = new ApplicationContext();
            await ListPetsAsync();

            Console.Write("Enter Pet ID: ");
            var pet = await db.Pets.FirstOrDefaultAsync(x => x.Id == id);
            if (pet == null)
            {
                Console.WriteLine("Pet not found.");
                return;
            }

            db.Pets.Remove(pet);

            try
            {
                await db.SaveChangesAsync();
                Console.WriteLine("Pet Deleted.");
            }
            catch (DbUpdateException exception)
            {
                Console.WriteLine(exception.Message);
            }
        }
    }
}
