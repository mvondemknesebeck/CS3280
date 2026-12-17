using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace Search
{
    /// <summary>
    /// Provides SQL query strings for searching and retrieving invoice data.
    /// </summary>
    internal class clsSearchSQL
    {

        /// <summary>
        /// Builds a SQL SELECT statement to retrieve distinct invoices, can be filtered by ID, date, or total cost.
        /// </summary>
        /// <param name="sInvoiceID">The invoice number to filter by, or an empty string to omit this filter.</param>
        /// <param name="sInvoiceDate">The invoice date to filter by, or an empty string to omit this filter.</param>
        /// <param name="dInvoiceTotalCost">The total cost to filter by, or -1 to omit this filter.</param>
        /// <param name="sDistinctColumn">Optional column name to get distinct values.</param>
        /// <returns>A formatted SQL query string ordered by total cost in ascending order.</returns>
        /// <exception cref="Exception">Thrown when an error occurs while constructing the SQL query.</exception>
        public static string GetInvoice(string sInvoiceID = "", string sInvoiceDate = "", double dInvoiceTotalCost = -1, string sDistinctColumn = "")
        {
            try
            {
                string sSQL = "SELECT * FROM Invoices WHERE 1=1";

                if (sDistinctColumn != "")
                {
                    if (sDistinctColumn != "InvoiceNum" && sDistinctColumn != "InvoiceDate" && sDistinctColumn != "TotalCost")
                    {
                        throw new ArgumentException("Invalid column name provided.");
                    }

                    sSQL = "SELECT DISTINCT(" + sDistinctColumn + ") FROM Invoices ORDER BY " + sDistinctColumn;
                    return sSQL;
                }

                if (sInvoiceID != "")
                {
                    sSQL += " AND InvoiceNum = " + sInvoiceID;
                }
                if (sInvoiceDate != "")
                {
                    sSQL += " AND InvoiceDate = #" + sInvoiceDate + "#";
                }
                if (dInvoiceTotalCost > -1)
                {
                    sSQL += " AND TotalCost = " + dInvoiceTotalCost;
                }

                sSQL += " ORDER BY TotalCost ASC";

                return sSQL;
            }
            catch (Exception ex)
            {
                throw new Exception(MethodInfo.GetCurrentMethod().DeclaringType.Name + "." +
                                    MethodInfo.GetCurrentMethod().Name + " -> " + ex.Message);
            }
        }
    }
}
