using System;
using System.Collections.Generic;
using System.Text;

namespace SOLIDPrinciples.DependencyInversion.Apply
{
    internal class Email : INotifier
    {
        public void send(string msg)
        {
            Console.WriteLine($"Sending Email with body {msg}");
        }
    }
}
