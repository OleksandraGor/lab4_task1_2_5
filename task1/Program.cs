using Task1_ChainOfResponsibility;

Console.OutputEncoding = System.Text.Encoding.UTF8;
Console.WriteLine("=== Завдання 1: Ланцюжок відповідальностей ===");
Console.WriteLine("       Система підтримки користувачів\n");

// Будуємо ланцюжок: 1 → 2 → 3 → 4
var level1 = new FirstLevelHandler();
var level2 = new SecondLevelHandler();
var level3 = new ThirdLevelHandler();
var level4 = new FourthLevelHandler();

level1.SetNext(level2)
      .SetNext(level3)
      .SetNext(level4);

bool running = true;
while (running)
{
    var request = new SupportRequest();
    level1.Handle(request);

    Console.WriteLine("\n────────────────────────────────────────");
    Console.Write("Бажаєте звернутися ще раз? (y/n): ");
    running = Console.ReadLine()?.Trim().ToLower() == "y";
    Console.WriteLine();
}

Console.WriteLine("Дякуємо за звернення! До побачення.");
Console.WriteLine("\nНатисніть будь-яку клавішу для виходу...");
Console.ReadKey();
