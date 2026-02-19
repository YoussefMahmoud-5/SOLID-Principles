namespace SOLIDPrinciples.SingleResponsibility.Apply
{
    internal class InvoiceSaver
    {
        private Invoice invoice;
        public InvoiceSaver(Invoice invoice)
        {
            this.invoice = invoice;
        }
        // Save Invoice Detials 
        public void SaveInovice(string fileName) => Console.WriteLine($"Invoice Book {invoice.Book.Name} Saved to {fileName}");

    }
}
