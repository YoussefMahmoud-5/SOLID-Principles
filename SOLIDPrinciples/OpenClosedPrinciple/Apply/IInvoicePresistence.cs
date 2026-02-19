using System;
using System.Collections.Generic;
using System.Text;

namespace SOLIDPrinciples.OpenClosedPrinciple.Apply
{
    internal interface IInvoicePresistence
    {
        public void save(Invoice invoice);
    }
}
