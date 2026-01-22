using HusDjurHotellet.Data;
using HusDjurHotellet.Services;

await DbSeeder.DataBaseAsync();

bool Ongoing = true;
while (Ongoing)
{
    Console.WriteLine("Menu: List(1) | Add (2) | Update(3) | Delete(4) | Exit(5)");
    if (!int.TryParse(Console.ReadLine(), out var option))
    {
        Console.WriteLine("Invalid Input. Numbers Only.");
        continue;
    }

    switch (option)
    {
        case 1:
            await PetService.ListPetsAsync();
            break;
        case 2:
            await PetService.AddPetAsync();
            break;
        case 3:
            if (int.TryParse(Console.ReadLine(), out var IdE))
            {
                await PetService.UpdatePetAsync(IdE);
            }
            break;
        case 4:
            if (int.TryParse(Console.ReadLine(), out var IdD))
            {
                await PetService.UpdatePetAsync(IdD);
            }
            break;
        case 5:
            Console.WriteLine("Exiiting.");
            Ongoing = false;
            break;
        default:
            Console.WriteLine("Invalid Input.");
            break;

    }
}