using Task2_Mediator;

Console.OutputEncoding = System.Text.Encoding.UTF8;
Console.WriteLine("=== Завдання 2: Посередник (Mediator) ===\n");



var commandCentre = new CommandCentre(Array.Empty<Runway>());


var runway1 = new Runway(commandCentre);
var runway2 = new Runway(commandCentre);


var centre = new CommandCentre(new[] { runway1, runway2 });


var aircraft1 = new Aircraft("Boeing-737", centre);
var aircraft2 = new Aircraft("Airbus-A320", centre);
var aircraft3 = new Aircraft("Antonov-26", centre);

Console.WriteLine("── Посадка двох літаків ──");
aircraft1.Land();
Console.WriteLine();
aircraft2.Land();
Console.WriteLine();

Console.WriteLine("── Спроба посадки третього (немає вільних смуг) ──");
aircraft3.Land();
Console.WriteLine();

Console.WriteLine("── Boeing злітає, звільняє смугу ──");
aircraft1.TakeOff();
Console.WriteLine();

Console.WriteLine("── Тепер Antonov може сісти ──");
aircraft3.Land();
Console.WriteLine();

Console.WriteLine("── Всі злітають ──");
aircraft2.TakeOff();
aircraft3.TakeOff();

Console.WriteLine("\nНатисніть будь-яку клавішу для виходу...");
Console.ReadKey();
