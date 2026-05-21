namespace Task2_Mediator
{

    public class CommandCentre : ICommandCentre
    {
        private readonly List<Runway> _runways = new();
        private readonly Dictionary<Aircraft, Runway> _occupiedRunways = new();

        public CommandCentre(IEnumerable<Runway> runways)
        {
            _runways.AddRange(runways);
        }

        public void RequestLanding(Aircraft aircraft)
        {

            Runway? freeRunway = _runways.FirstOrDefault(r => !r.IsBusy);

            if (freeRunway == null)
            {
                Console.WriteLine($"  [CommandCentre] Немає вільних злітно-посадкових смуг. " +
                                  $"{aircraft.Name} — очікуйте.");
                return;
            }

            freeRunway.TryOccupy();
            _occupiedRunways[aircraft] = freeRunway;
            Console.WriteLine($"  [CommandCentre] {aircraft.Name} отримав дозвіл на посадку. " +
                              $"Смуга: {freeRunway.Id.ToString()[..8]}");
        }

        public void RequestTakeOff(Aircraft aircraft)
        {
            if (!_occupiedRunways.TryGetValue(aircraft, out Runway? runway))
            {
                Console.WriteLine($"  [CommandCentre] {aircraft.Name} не займає жодної смуги.");
                return;
            }

            runway.Free();
            _occupiedRunways.Remove(aircraft);
            Console.WriteLine($"  [CommandCentre] {aircraft.Name} злетів. " +
                              $"Смуга {runway.Id.ToString()[..8]} звільнена.");
        }
    }
}
