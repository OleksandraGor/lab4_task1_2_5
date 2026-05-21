namespace Task2_Mediator
{
   
    public class Aircraft
    {
        public string Name { get; }
        public bool IsTakingOff { get; set; }

        private readonly ICommandCentre _commandCentre;

        public Aircraft(string name, ICommandCentre commandCentre)
        {
            Name = name;
            _commandCentre = commandCentre;
        }

        public void Land()
        {
            Console.WriteLine($"[{Name}] Запит на посадку.");
            _commandCentre.RequestLanding(this);
        }

        public void TakeOff()
        {
            Console.WriteLine($"[{Name}] Запит на зліт.");
            _commandCentre.RequestTakeOff(this);
        }
    }
}
