using System;
using System.Collections.Generic;
using System.Text;

namespace SOLIDPrinciples.LiskovSubsitution.Apply.EX02
{
    internal class MotorBike : IBike
    {
        int speed;
        bool motorTurnOn;
        public void MotorTurnOn()
        {
            motorTurnOn = true;
        }

        public void Speed()
        {
            speed = 100;
        }
    }
}
