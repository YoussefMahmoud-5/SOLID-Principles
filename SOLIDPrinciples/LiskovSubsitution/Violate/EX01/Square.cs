using System;
using System.Collections.Generic;
using System.Text;

namespace SOLIDPrinciples.LiskovSubsitution.Violate.EX01
{
    internal class Square : Rectangle
    {
        public override int Width
        {
            set
            {
                base.Width = value;
                base.Hight = value;
            }
        }
        public override int Hight
        {
            set
            {
                base.Hight = value;
                base.Width = value;
            }
        }
    }
}
