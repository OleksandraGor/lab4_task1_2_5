namespace Task2_Mediator
{
   

    public class Runway
    {
        public Guid Id { get; } = Guid.NewGuid();
        public bool IsBusy { get; private set; }

        private readonly ICommandCentre _commandCentre;

        public Runway(ICommandCentre commandCentre)
        {
            _commandCentre = commandCentre;
        }

        public bool TryOccupy()
        {
            if (IsBusy) return false;
            IsBusy = true;
            HighlightRed();
            return true;
        }

        public void Free()
        {
            IsBusy = false;
            HighlightGreen();
        }

        private void HighlightRed()
            => Console.WriteLine($"  [Runway {Id.ToString()[..8]}] Зайнята!");

        private void HighlightGreen()
            => Console.WriteLine($"  [Runway {Id.ToString()[..8]}] Вільна!");
    }
}
