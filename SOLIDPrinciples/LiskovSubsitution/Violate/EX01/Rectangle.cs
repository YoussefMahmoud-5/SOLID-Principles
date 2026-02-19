using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Channels;

namespace SOLIDPrinciples.LiskovSubsitution.Violate.EX01
{
    internal class Rectangle
    {
        public virtual int Width { get; set; }
        public virtual int Hight { get; set; }
        public void GetArea() => Console.WriteLine(Width *  Hight);
    }
}
