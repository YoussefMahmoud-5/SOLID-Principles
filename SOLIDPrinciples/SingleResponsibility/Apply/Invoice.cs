using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Channels;

namespace SOLIDPrinciples.SingleResponsibility.Apply
{
    internal class Invoice
    {
        public Book Book { get; set; }
        public int Quantity { get; set; }
        public decimal DiscountRate { get; set; }
        public decimal TaxRate { get; set; }
        public decimal Total { get; set; }

        public Invoice(Book book, int quantity, decimal discountRate, decimal taxRate)
        {
            Book = book;
            Quantity = quantity;
            DiscountRate = discountRate;
            TaxRate = taxRate;
            Total = CalaculateTotal();
        }
        public decimal CalaculateTotal()
        {
            decimal subtotal = (Book.Price - (DiscountRate * Book.Price)) * Quantity;
            return subtotal * (TaxRate + 1);
        }

        }
}
