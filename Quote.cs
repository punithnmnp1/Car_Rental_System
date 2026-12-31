using System;
using System.Text.Json;

var cars = new (string Name, int Rate)[] {
    ("Toyota", 150), ("Hyundai", 160), ("Ford", 175),
    ("Maruti Suzuki", 190), ("Benz", 200), ("Lamborghini", 225)
};

if (args.Length == 1 && args[0] == "--list")
{
    for (int i = 0; i < cars.Length; i++)
        Console.WriteLine($"{i + 1}. {cars[i].Name} ({cars[i].Rate}/day)");
    return 0;
}

if (args.Length != 2 || !int.TryParse(args[0], out int model)
    || model < 1 || model > cars.Length || !int.TryParse(args[1], out int days) || days < 1)
{
    Console.Error.WriteLine("Supply a model ID (1-6) and positive whole days, or --list.");
    return 2;
}

var car = cars[model - 1];
var quote = new { model = car.Name, days, dailyRate = car.Rate, total = (long)days * car.Rate };
Console.WriteLine(JsonSerializer.Serialize(quote));
return 0;
