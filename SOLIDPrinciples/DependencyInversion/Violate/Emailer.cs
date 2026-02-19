using System;
using System.Collections.Generic;
using System.Text;

namespace SOLIDPrinciples.DependencyInversion.Violate
{
    internal class Emailer
    {
        public void SendEmail(string msg)
        {
            Console.WriteLine($"Sending Email with Body : {msg}");
        }
    }
}
