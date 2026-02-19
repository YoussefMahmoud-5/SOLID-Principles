using System;
using System.Collections.Generic;
using System.Text;

namespace SOLIDPrinciples.LiskovSubsitution.Apply.EX01
{
    internal class Square : Shape
    {
        public int Side { get; set; }

        public override void GetArea()
        {
            Console.WriteLine(Side * Side);
        }
    }
}
