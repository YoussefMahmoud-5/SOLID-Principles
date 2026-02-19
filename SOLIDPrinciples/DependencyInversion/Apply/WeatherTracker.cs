namespace SOLIDPrinciples.DependencyInversion.Apply
{
    internal class WeatherTracker
    {
        private readonly INotifier notifier;

        public WeatherTracker(INotifier notifier)
        {
            this.notifier = notifier;
        }
        public void SendCurrentCondition(string condition)
        {
            if (condition == "Hot")
                notifier.send(condition);
        }
    }
}
