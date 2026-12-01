using System;
using System.Collections.Generic;
using System.Text;
using System.IO;
using System.Data;
using System.Data.OleDb;

namespace InvoiceProjectPrototype
{
    public class clsDataAccess
    {
        /// <summary>
        /// databasePath variable
        /// </summary>
        private readonly string databasePath;
        /// <summary>
        /// ConnectionString variable
        /// </summary>
        private readonly string connectionString;
        /// <summary>
        /// Constructor to initialize the connection
        /// </summary>
        public clsDataAccess()
        { 
            string databasePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory,"Invoice.accdb");
            connectionString = "Provider=Microsoft.ACE.OLEDB.12.0;" + "Data Source=" + databasePath + ";";
        }

        /// <summary>
        /// Executes SQL query
        /// </summary>
        public DataSet ExecuteSQLStatement(string sql,ref int returnValue,params OleDbParameter[] parameters)
        {
            using (OleDbConnection connection = new OleDbConnection(connectionString))
            {
                connection.Open();
                using (OleDbCommand command = new OleDbCommand(sql, connection))
                {
                    command.Parameters.AddRange(parameters);
                    using (OleDbDataAdapter adapter = new OleDbDataAdapter(command))
                    {
                        DataSet ds = new DataSet();
                        returnValue = adapter.Fill(ds);
                        return ds;
                    }
                }
            }
        }
    }
}
