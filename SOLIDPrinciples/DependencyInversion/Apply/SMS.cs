using System;
using System.Collections.Generic;
using System.Text;

namespace SOLIDPrinciples.DependencyInversion.Apply
{
    internal class SMS : INotifier
    {
        public void send(string msg)
        {
            Console.WriteLine($"Sending SMS with body {msg}");
        }
    }
}
