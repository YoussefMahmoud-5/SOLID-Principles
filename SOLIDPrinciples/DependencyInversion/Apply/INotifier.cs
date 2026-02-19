using System;
using System.Collections.Generic;
using System.Text;

namespace SOLIDPrinciples.DependencyInversion.Apply
{
    internal interface INotifier
    {
        void send(string msg);
    }
}
