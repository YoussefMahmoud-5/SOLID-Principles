using System;
using System.Collections.Generic;
using System.Text;

namespace SOLIDPrinciples.InterfaceSegrigation.Violate
{
    internal class EBook : IBookMethods
    {
        public void DownLoad()
        {
            Console.WriteLine("EBook Can ==> DownLoaded");
        }

        public void Print()
        {
            throw new Exception("Can't Printed");
        }

        public void Save()
        {
            throw new Exception("Can't Saved");
        }
    }
}
