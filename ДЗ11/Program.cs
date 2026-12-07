using Homework11;

Console.WriteLine("Задача 1. Система инвентаря");
Inventory.Run();

Console.WriteLine("\nЗадача 2. Система эффектов");
Effects.Run();

Console.WriteLine("\nЗадача 3. MyList<T>");
MyList<string> items = new(1);
items.Add("Меч");
items.Add("Лук");
items.Erase(0);
Console.WriteLine($"После удаления первого элемента остался {items[0]}.");
Console.WriteLine($"Размер списка — {items.Size}, вместимость — {items.Capacity}.");
