using Task5_Memento;

Console.OutputEncoding = System.Text.Encoding.UTF8;



var editor = new TextEditor();



Console.WriteLine("── Крок 1: Вводимо текст ──");
editor.Type("Привіт, ");
editor.Type("це мій документ. ");
editor.Type("Третє речення.");
editor.PrintDocument();

Console.WriteLine("\n── Крок 2: Відміняємо останні 2 зміни ──");
editor.Undo();
editor.PrintDocument();
Console.WriteLine();
editor.Undo();
editor.PrintDocument();


Console.WriteLine("\n── Крок 3: Міняємо шрифт ──");
editor.ChangeFont("Times New Roman", 14);
editor.PrintDocument();

Console.WriteLine("\n── Крок 4: Ще раз міняємо шрифт ──");
editor.ChangeFont("Consolas", 16);
editor.PrintDocument();

Console.WriteLine("\n── Крок 5: Відміняємо зміну шрифту ──");
editor.Undo();
editor.PrintDocument();



Console.WriteLine("\n── Крок 6: Повністю замінюємо текст ──");
editor.ReplaceContent("Зовсім інший текст після заміни!");
editor.PrintDocument();

Console.WriteLine("\n── Крок 7: Очищаємо документ ──");
editor.Clear();
editor.PrintDocument();

Console.WriteLine("\n── Крок 8: Відміняємо все назад ──");
while (editor.HistoryCount > 0)
    editor.Undo();
editor.PrintDocument();

Console.WriteLine("\n── Крок 9: Спроба Undo коли нічого немає ──");
editor.Undo();

Console.WriteLine("\nНатисніть будь-яку клавішу для виходу...");
Console.ReadKey();
