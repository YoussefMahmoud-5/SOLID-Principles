using System;
using System.Collections.Generic;
using System.Text;

namespace SOLIDPrinciples.InterfaceSegrigation.Apply
{
    internal class EBook : IDownLoadable
    {
        public void DownLoad()
        {
            Console.WriteLine("EBook Can DownLoad");
        }
    }
}
