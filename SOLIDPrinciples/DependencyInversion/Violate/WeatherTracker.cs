using System;
using System.Collections.Generic;
using System.Text;

namespace SOLIDPrinciples.DependencyInversion.Violate
{
    internal class WeatherTracker
    {
        Emailer emailer;
        public WeatherTracker()
        {
            emailer = new Emailer(); 
        }
        public void SendCurrentCondition(string condition)
        {
            if (condition == "Hot")
                emailer.SendEmail(condition);
        }
    }
}
