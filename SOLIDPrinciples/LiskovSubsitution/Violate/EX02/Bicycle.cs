using System;
using System.Collections.Generic;
using System.Text;

namespace SOLIDPrinciples.LiskovSubsitution.Violate.EX02
{
    internal class Bicycle : IBike
    {
        int speed;
        public void Speed()
        {
            speed = 40;
        }
        public void MotorTurnOn()
        {
            throw new Exception("NO ENGING IN");
        }

    }
}
