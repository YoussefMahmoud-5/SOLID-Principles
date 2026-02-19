using System;
using System.Collections.Generic;
using System.Text;

namespace SOLIDPrinciples.OpenClosedPrinciple.Violate
{
    internal class InvoicePresistence
    {
        private Invoice invoice;
        public InvoicePresistence(Invoice invoice)
        {
            this.invoice = invoice;
        }
        // Save Invoice Detials 
        public void SaveInovice(string saveWay)
        {
            if (saveWay == "File")
                Console.WriteLine($"Invoice Book {invoice.Book.Name} Saved to File");
            else if (saveWay == "Json")
                Console.WriteLine("Inovice Book Related to Json");
            else if (saveWay == "Text")
                Console.WriteLine("Invoice Book Related To Text");
            else
                Console.WriteLine("Invaled Way");
        }

    }
}
