using System;
using System.Collections.Generic;
using System.Text;

namespace MS.SalesTax.UI
{
    internal class CTransaction
    {
        public double TaxRate { get; set; }
        public double CalculateSalesTax(double amount, double rate)
        {
            amount *= rate;
            return amount;
        }
        public CTransaction(double taxrate = .05)
        {
            TaxRate = taxrate;
        }
    }
}
