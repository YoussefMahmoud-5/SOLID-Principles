using System;
using System.Collections.Generic;
using System.Text;

namespace SOLIDPrinciples.OpenClosedPrinciple.Apply
{
    internal class FileInvoicePresistence : IInvoicePresistence
    {
        public void save(Invoice invoice)
        {
            Console.WriteLine($"Invoice Book {invoice.Book.Name} is related to File");
        }
    }
}
