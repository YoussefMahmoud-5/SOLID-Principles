using System;
using System.Collections.Generic;
using System.Text;

namespace SOLIDPrinciples.SingleResponsibility.Apply
{
    internal class InvoicePrinter
    {
        private Invoice invoice;
        public InvoicePrinter(Invoice invoice)
        {
            this.invoice = invoice;
        }
        // Print Invoice Detials
        public void PrintInvoice() => Console.WriteLine($"Invoice ==> Book {invoice.Book.Name}, Quantity: {invoice.Quantity} , Total: {invoice.Total}");

    }
}
