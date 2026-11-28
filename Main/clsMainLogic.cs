using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Data;
using System.Data.OleDb;
using System.IO;
using System.Reflection;
using System.Text;
using System.Windows.Media.Animation;

namespace InvoiceProjectPrototype.Main
{
    public class clsItem
    {
        public string ItemCode { get; set; } = "";
        public string ItemDesc { get; set; } = "";
        public decimal Cost { get; set; }

        public override string ToString() => $"{ItemCode} - {ItemDesc}";
    }

    public class clsInvoice
    {
        public int InvoiceNum { get; set; }
        public DateTime InvoiceDate { get; set; }
        public ObservableCollection<clsItem> LineItems { get; set; } = new ObservableCollection<clsItem>();
    }

    public class clsMainLogic
    {
        private clsMainSQL Queries = new clsMainSQL();
        
        // connection string
        private string sConn = @"Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + Directory.GetCurrentDirectory() + "\\Invoice.accdb";

        public List<clsItem> GetAllItems()
        {
            try
            {
                List<clsItem> Items = new List<clsItem>();
                DataTable dt = RunQuery(Queries.SelectAllItems());

                foreach (DataRow row in dt.Rows)
                {
                    Items.Add(new clsItem
                    {
                        ItemCode = row["ItemCode"].ToString() ?? "",
                        ItemDesc = row["ItemDesc"].ToString() ?? "",
                        Cost = Convert.ToDecimal(row["Cost"])
                    });
                }
                return Items;
            }
            catch (Exception)
            {
                throw new Exception("Error with fetching all items");
            }
        }

        public clsInvoice? GetInvoice(int InvoiceNum)
        {
            try
            {
                DataTable dt = RunQuery(Queries.SelectInvoiceByID(InvoiceNum));
                if (dt.Rows.Count == 0) return null;

                DataRow row = dt.Rows[0];
                clsInvoice invoice = new clsInvoice
                {
                    InvoiceNum = Convert.ToInt32(row["InvoiceNum"]),
                    InvoiceDate = Convert.ToDateTime(row["InvoiceDate"])
                };

                DataTable dtItems = RunQuery(Queries.SelectLineItemsByInvoiceID(InvoiceNum));
                foreach (DataRow itemRow in dtItems.Rows)
                {
                    invoice.LineItems.Add(new clsItem
                    {
                        ItemCode = itemRow["ItemCode"].ToString() ?? "",
                        ItemDesc = itemRow["ItemDesc"].ToString() ?? "",
                        Cost = Convert.ToDecimal(itemRow["Cost"])
                    });
                }
                return invoice;
            }
            catch (Exception)
            {
                throw new Exception("Error with fetching invoice");
            }
        }

        public decimal GetTotalCost(IEnumerable<clsItem> items)
        {
            try 
            { 
                return items.Sum(x => x.Cost); 
            }
            catch (Exception)
            {
                throw new Exception("Error with getting total cost");
            }
        }

        public int SaveNewInvoice(DateTime date, IEnumerable<clsItem> items)
        {
            try
            {
                var list = items.ToList();
                RunNonQuery(Queries.InsertInvoice(date.ToString("M/d/yyyy"), GetTotalCost(list)));

                int newID = Convert.ToInt32(RunScalar(Queries.SelectMaxInvoiceNum()));

                for (int i = 0; i < list.Count; i++)
                {
                    RunNonQuery(Queries.InsertLineItem(newID, i + 1, list[i].ItemCode));
                }
                return newID;
            }
            catch (Exception)
            {
                throw new Exception("Error with saving new invoice");
            }
        }

        public void UpdateInvoice(int InvoiceNum, DateTime date, IEnumerable<clsItem> items)
        {
            try
            {
                var list = items.ToList();
                RunNonQuery(Queries.UpdateInvoice(InvoiceNum, date.ToString("M/d/yyyy"), GetTotalCost(list)));
                RunNonQuery(Queries.DeleteLineItemsByInvoiceID(InvoiceNum));

                for (int i = 0; i < list.Count; i++)
                {
                    RunNonQuery(Queries.InsertLineItem(InvoiceNum, i + 1, list[i].ItemCode));
                }
            }
            catch (Exception)
            {
                throw new Exception("Error with updating invoice");
            }
        }

        private DataTable RunQuery(string sql)
        {
            try
            {
                DataTable dt = new DataTable();
                using OleDbConnection conn = new OleDbConnection(sConn);
                using OleDbDataAdapter da = new OleDbDataAdapter(sql, conn);
                da.Fill(dt);
                return dt;
            }
            catch (Exception)
            {
                throw new Exception("Error with DataTable");
            }
        }

        private void RunNonQuery(string sql)
        {
            try
            {
                using OleDbConnection conn = new OleDbConnection(sConn);
                conn.Open();
                using OleDbCommand cmd = new OleDbCommand(sql, conn);
                cmd.ExecuteNonQuery();
            }
            catch (Exception)
            {
                throw new Exception("Error with running non-query fetch");
            }
        }

        private object? RunScalar(string sql)
        {
            try
            {
                using OleDbConnection conn = new OleDbConnection(sConn);
                conn.Open();
                using OleDbCommand cmd = new OleDbCommand(sql, conn);
                return cmd.ExecuteScalar();
            }
            catch (Exception)
            {
                throw new Exception("Error with scalar");
            }
        }
    }
}