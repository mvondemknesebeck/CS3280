using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Search
{
    /// <summary>
    /// Represents an invoice with an ID, date, and total cost.
    /// </summary>
    internal class Invoice
    {
        /// <summary>
        /// Gets or sets the ID for the invoice.
        /// </summary>
        public string sInvoiceID { get; set; }

        /// <summary>
        /// Gets or sets the date of the invoice.
        /// </summary>
        public string sInvoiceDate { get; set; }

        /// <summary>
        /// Gets or sets the total cost of the invoice.
        /// </summary>
        public double dInvoiceTotalCost { get; set; }

        /// <summary>
        /// Returns a string representation of the invoice containing its ID, date, and total cost.
        /// </summary>
        /// <returns>A formatted string displaying the invoice ID, date, and total cost.</returns>
        public override string ToString()
        {
            return $"{sInvoiceID} - {sInvoiceDate} - {dInvoiceTotalCost}";
        }
    }
}
