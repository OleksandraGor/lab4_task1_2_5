namespace Task1_ChainOfResponsibility
{
    public class SupportRequest
    {
        public string? Category    { get; set; }  
        public string? SubCategory { get; set; }  
        public string? Urgency     { get; set; } 
        public string? Description { get; set; }
    }

    public abstract class SupportHandler
    {
        protected SupportHandler? _next;

        public SupportHandler SetNext(SupportHandler next)
        {
            _next = next;
            return next;  
        }

        public abstract void Handle(SupportRequest request);

        protected void PassToNext(SupportRequest request)
        {
            if (_next != null)
                _next.Handle(request);
            else
            {
                Console.WriteLine("\n  Нажаль, підходящий рівень підтримки не знайдено.");
                Console.WriteLine("  Починаємо спочатку...\n");
            }
        }
    }
}
