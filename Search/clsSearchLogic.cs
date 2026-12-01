using System;
using System.Collections.Generic;
using System.Text;
using System.Data;
using System.Data.OleDb;

namespace InvoiceProjectPrototype.Search
{
    public class clsSearchLogic
    {
        /// <summary>
        /// Searchsql variable 
        /// </summary>
        private readonly clsSearchSQL searchSQL;
        /// <summary>
        /// dataAccess variable
        /// </summary>
        private readonly clsDataAccess dataAccess;
        /// <summary>
        /// constructor
        /// </summary>
        public clsSearchLogic()
        {
            searchSQL = new clsSearchSQL();
            dataAccess = new clsDataAccess();
        }
        /// <summary>
        /// Retreives invoices from DB and fills the search window.
        /// </summary>
        public DataTable LoadInvoices()
        {
            return ExecuteQuery(searchSQL.SelectAllInvoices());
        }
        /// <summary>
        /// Retrieves invoice numbers to be filtered
        /// </summary>
        /// <returns></returns>
        public DataTable LoadInvoiceNumbers()
        {
            return ExecuteQuery(searchSQL.SelectInvoiceNumbers());
        }
        /// <summary>
        /// Retrieves invoice dates to be filtered
        /// </summary>
        public DataTable LoadInvoiceDates()
        {
            return ExecuteQuery(searchSQL.SelectInvoiceDates());
        }
        /// <summary>
        /// Retrieves total charges
        /// </summary>
        public DataTable LoadTotalCharges()
        {
            return ExecuteQuery(searchSQL.SelectTotalCharges());
        }
        /// <summary>
        /// Filters the invoice
        /// </summary>
        /// <param name="invoiceNumber"></param>
        /// <param name="invoiceDate"></param>
        /// <param name="totalCharge"></param>
        /// <returns></returns>
        public DataTable FilterInvoices(int? invoiceNumber,DateTime? invoiceDate,decimal? totalCharge)
        {
            string sql = searchSQL.SelectFilteredInvoices(invoiceNumber, invoiceDate, totalCharge);
            List<OleDbParameter> parameters = new List<OleDbParameter>();
            if (invoiceNumber.HasValue)
            {
                parameters.Add(new OleDbParameter("InvoiceNum", OleDbType.Integer)
                {
                    Value = invoiceNumber.Value
                });
            }
            if (invoiceDate.HasValue)
            {
                parameters.Add(new OleDbParameter("InvoiceDate", OleDbType.Date)
                {
                    Value = invoiceDate.Value.Date
                });
            }
            if (totalCharge.HasValue)
            {
                parameters.Add(new OleDbParameter("TotalCharge", OleDbType.Currency)
                {
                    Value = totalCharge.Value
                });
            }
            return ExecuteQuery(sql, parameters.ToArray());
        }
        private DataTable ExecuteQuery(string sql,params OleDbParameter[] parameters)
        {
            int returnValue = 0;
            DataSet ds = dataAccess.ExecuteSQLStatement(sql, ref returnValue, parameters);
            return ds.Tables[0];
        }

    }
}
