using System;
using System.Collections.Generic;
using System.Text;

namespace SOLIDPrinciples.InterfaceSegrigation.Violate
{
    internal class PrintedBook : IBookMethods
    {
        public void DownLoad()
        {
            throw new Exception("PrintedBook Can't DownLoad");
        }

        public void Print()
        {
            Console.WriteLine("PrintedBook Can Printed");
        }

        public void Save()
        {
            Console.WriteLine("PrintedBook Can Saved");
        }
    }
}
