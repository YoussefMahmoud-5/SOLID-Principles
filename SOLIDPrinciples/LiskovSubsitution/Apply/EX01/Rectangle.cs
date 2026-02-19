using System;
using System.Collections.Generic;
using System.Text;

namespace SOLIDPrinciples.LiskovSubsitution.Apply.EX01
{
    internal class Rectangle : Shape
    {
        public int Width { get; set; }
        public int Higth { get; set; }
        public override void GetArea()
        {
            Console.WriteLine(Width * Higth);
        }
    }
}
