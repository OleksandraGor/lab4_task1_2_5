namespace Task1_ChainOfResponsibility
{
  //первая
    public class FirstLevelHandler : SupportHandler
    {
        public override void Handle(SupportRequest request)
        {
         
            Console.WriteLine("--------  Рівень 1: Загальна підтримка   ----------");
   
            Console.WriteLine("  З чим вам потрібна допомога?");
            Console.WriteLine("  1. Питання щодо оплати/рахунків");
            Console.WriteLine("  2. Технічна проблема");
            Console.WriteLine("  3. Питання щодо акаунту");
            Console.WriteLine("  4. Інше");
            Console.Write("  Ваш вибір: ");

            string? input = Console.ReadLine();
            switch (input?.Trim())
            {
                case "1": request.Category = "billing";   break;
                case "2": request.Category = "technical"; break;
                case "3": request.Category = "account";   break;
                case "4": request.Category = "other";     break;
                default:
                    Console.WriteLine("  Невірний вибір.\n");
                    Handle(request);
                    return;
            }

            // несправились , откат 
            PassToNext(request);
        }
    }

    // уравень два уточнение
    public class SecondLevelHandler : SupportHandler
    {
        public override void Handle(SupportRequest request)
        {
           
            Console.WriteLine("---------- Рівень 2: Уточнення проблеми  ---------     ");


            if (request.Category == "billing")
            {
                Console.WriteLine("  Яке саме питання щодо оплати?");
                Console.WriteLine("  1. Не прийшов рахунок");
                Console.WriteLine("  2. Помилкове списання");
                Console.WriteLine("  3. Хочу змінити тариф");
                Console.Write("  Ваш вибір: ");
                string? input = Console.ReadLine();

                if (input?.Trim() == "3")
                {
                  
                    request.SubCategory = "tariff_change";
                    Console.WriteLine("\n  + [Рівень 2] Зміна тарифу — оброблено!");
                    Console.WriteLine("  Наш менеджер надішле вам список тарифів на email.");
                    return;
                }
                request.SubCategory = input?.Trim() == "1" ? "no_invoice" : "wrong_charge";
            }
            else if (request.Category == "technical")
            {
                Console.WriteLine("  Яка технічна проблема?");
                Console.WriteLine("  1. Не працює інтернет");
                Console.WriteLine("  2. Проблема з додатком");
                Console.WriteLine("  3. Пристрій не підключається");
                Console.Write("  Ваш вибір: ");
                string? input = Console.ReadLine();

                if (input?.Trim() == "2")
                {
                    request.SubCategory = "app_issue";
                    Console.WriteLine("\n  + [Рівень 2] Проблема з додатком — оброблено!");
                    Console.WriteLine("  Спробуйте перевстановити додаток або очистити кеш.");
                    return;
                }
                request.SubCategory = input?.Trim() == "1" ? "no_internet" : "device";
            }
            else if (request.Category == "account")
            {
                Console.WriteLine("  Яке питання щодо акаунту?");
                Console.WriteLine("  1. Забув пароль");
                Console.WriteLine("  2. Акаунт заблоковано");
                Console.WriteLine("  3. Зміна особистих даних");
                Console.Write("  Ваш вибір: ");
                string? input = Console.ReadLine();

                if (input?.Trim() == "1")
                {
                    request.SubCategory = "forgot_password";
                    Console.WriteLine("\n  + [Рівень 2] Відновлення паролю — оброблено!");
                    Console.WriteLine("  Лист для відновлення паролю надіслано на вашу пошту.");
                    return;
                }
                request.SubCategory = input?.Trim() == "2" ? "blocked" : "data_change";
            }
            else
            {
                // Кчтото не подходит, просто передаем дальше
                request.SubCategory = "other";
            }

            PassToNext(request);
        }
    }

    //уровень 3 уточнение срочности
    public class ThirdLevelHandler : SupportHandler
    {
        public override void Handle(SupportRequest request)
        {
            Console.WriteLine("------- Рівень 3: Спеціалізована підтримка  -------------");
   
            Console.WriteLine("  Наскільки термінова ваша проблема?");
            Console.WriteLine("  1. Не дуже термінова (можу почекати)");
            Console.WriteLine("  2. Термінова (впливає на роботу прямо зараз)");
            Console.Write("  Ваш вибір: ");

            string? input = Console.ReadLine();

            if (input?.Trim() == "1")
            {
                request.Urgency = "low";
                Console.WriteLine("\n  + [Рівень 3] Запит зареєстровано.");
                Console.WriteLine("  Спеціаліст зв'яжеться з вами протягом 24 годин.");
                return;
            }
            else if (input?.Trim() == "2")
            {
                request.Urgency = "high";
                PassToNext(request);
            }
            else
            {
                Console.WriteLine("  Невірний вибір.");
                Handle(request);
            }
        }
    }

    // уровень 4, старший специалист, Наташа мы всё уронили 
    public class FourthLevelHandler : SupportHandler
    {
        public override void Handle(SupportRequest request)
        {
            Console.WriteLine("------------  Рівень 4: Старший спеціаліст  ---------      ║");
           
            Console.WriteLine($"  Категорія: {request.Category}");
            Console.WriteLine($"  Підкатегорія: {request.SubCategory}");
            Console.WriteLine($"  Терміновість: висока");
            Console.Write("\n  Опишіть проблему детально: ");
            request.Description = Console.ReadLine();

            Console.WriteLine("\n  + [Рівень 4] Ваш запит передано старшому спеціалісту.");
            Console.WriteLine("  Очікуйте дзвінка протягом 15 хвилин.");
            Console.WriteLine("  Номер вашого звернення: " +
                              $"#{new Random().Next(100000, 999999)}");
        }
    }
}
