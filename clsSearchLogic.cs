using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Media;
using System.Windows.Media.Media3D;

namespace Search
{
    /// <summary>
    /// Handles the business logic for searching and retrieving invoice records.
    /// </summary>
    internal class clsSearchLogic
    {
        /// <summary>
        /// Database access used to execute SQL queries.
        /// </summary>
        private clsDataAccess db = new clsDataAccess();

        /// <summary>
        /// Retrieves a list of invoices from the database, can be filtered by ID, date, or total cost.
        /// </summary>
        /// <param name="sInvoiceID">The invoice ID to filter by, or an empty string to ignore.</param>
        /// <param name="sInvoiceDate">The invoice date to filter by, or an empty string to ignore.</param>
        /// <param name="dInvoiceTotalCost">The total cost to filter by, or -1 to ignore.</param>
        /// <returns>A list of Invoice objects matching the search criteria.</returns>
        public List<Invoice> getInvoices(string sInvoiceID = "", string sInvoiceDate = "", double dInvoiceTotalCost = -1)
        {
            List<Invoice> invoices = new List<Invoice>();
            int rowsReturned = 0;

            string sSQL = clsSearchSQL.GetInvoice();

            if (sInvoiceID != "" || sInvoiceDate != ""  || dInvoiceTotalCost != -1)
            {
                sSQL = clsSearchSQL.GetInvoice(sInvoiceID, sInvoiceDate, dInvoiceTotalCost);
            }

                DataSet ds = db.ExecuteSQLStatement(sSQL, ref rowsReturned);

            if (ds != null && ds.Tables.Count > 0)
            {
                foreach (DataRow row in ds.Tables[0].Rows)
                {
                    Invoice invoice = new Invoice()
                    {
                        sInvoiceID = row["InvoiceNum"].ToString(),
                        sInvoiceDate = Convert.ToDateTime(row["InvoiceDate"].ToString()).ToShortDateString(),
                        dInvoiceTotalCost = Convert.ToDouble(row["TotalCost"].ToString())
                    };
                    invoices.Add(invoice);
                }
            }
            return invoices;
        }

        /// <summary>
        /// Retrieves a list of distinct values for a database column.
        /// </summary>
        /// <typeparam name="T">The data type to convert the column values into.</typeparam>
        /// <param name="sDistinctColumn">The name of the column to query for distinct values.</param>
        /// <returns>A list of distinct values cast to type T.</returns>
        /// <exception cref="Exception">Thrown when an error occurs when getting or converting the distinct values.</exception>
        public List<T> getDistinctValues<T>(string sDistinctColumn)
        {
            try
            {
                List<T> values = new List<T>();
                int iRet = 0;

                string sSQL = clsSearchSQL.GetInvoice(sDistinctColumn: sDistinctColumn);
                DataSet ds = db.ExecuteSQLStatement(sSQL, ref iRet);

                if (ds != null && ds.Tables.Count > 0)
                {
                    foreach (DataRow row in ds.Tables[0].Rows)
                    {
                        values.Add((T)Convert.ChangeType(row[0], typeof(T)));
                    }
                }

                return values;
            }
            catch (Exception ex)
            {
                throw new Exception(MethodInfo.GetCurrentMethod().DeclaringType.Name + "." +
                                    MethodInfo.GetCurrentMethod().Name + " -> " + ex.Message);
            }
        }

    }
}
