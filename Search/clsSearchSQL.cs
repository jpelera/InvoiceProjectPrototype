using System;
using System.Collections.Generic;
using System.Text;

namespace InvoiceProjectPrototype.Search
{
    public class clsSearchSQL
    {
        /// <summary>
        /// Retrieves all invoices for the search window
        /// </summary>
        /// <returns>All invoices</returns>
        public string SelectAllInvoices()
        {
            string sSQL = "SELECT * FROM Invoices ORDER BY InvoiceNum";
            return sSQL;
        }
        /// <summary>
        /// Retrieves unique invoice numbers
        /// </summary>
        /// <returns></returns>
        public string SelectInvoiceNumbers()
        {
            string sSQL = "SELECT DISTINCT InvoiceNum FROM Invoices ORDER BY InvoiceNum";
            return sSQL;
        }
        /// <summary>
        /// Retrieves unique invoice dates
        /// </summary>
        /// <returns></returns>
        public string SelectInvoiceDates()
        {
            string sSQL = "SELECT DISTINCT DateValue(InvoiceDate) AS InvoiceDay " + "FROM Invoices ORDER BY DateValue(InvoiceDate)";
            return sSQL;
        }
        /// <summary>
        /// Retrieves unique total charges sorted ins ascending order.
        /// </summary>
        /// <returns></returns>
        public string SelectTotalCharges()
        {
            string sSQL = "SELECT DISTINCT TotalCost FROM Invoices ORDER BY TotalCost ASC";
            return sSQL;
        }
        /// <summary>
        /// Retrieves the invoices matching the filter criteria
        /// </summary>
        /// <param name="invoiceNumber"></param>
        /// <param name="invoiceDate"></param>
        /// <param name="totalCharge"></param>
        /// <returns></returns>
        public string SelectFilteredInvoices(int? invoiceNumber,DateTime? invoiceDate,decimal? totalCharge)
        {
            string sSQL = "SELECT * FROM Invoices";
            List<string> conditions = new List<string>();
            if (invoiceNumber.HasValue)
            {
                conditions.Add("InvoiceNum = ?");
            }
            if (invoiceDate.HasValue)
            {
                conditions.Add("DateValue(InvoiceDate) = ?");
            }
            if (totalCharge.HasValue)
            {
                conditions.Add("TotalCost = ?");
            }
            if (conditions.Count > 0)
            {
                sSQL += " WHERE " + string.Join(" AND ", conditions);
            }
            sSQL += " ORDER BY InvoiceNum";
            return sSQL;
        }
    }
}
