namespace SOLIDPrinciples.InterfaceSegrigation.Apply
{
    internal class PrintedBook : IPrintable, ISaveable
    {
        public void Print()
        {
            Console.WriteLine("Printed Book Can Print");
        }

        public void Save()
        {
            Console.WriteLine("Printed Book Can Save");
        }
    }
}
