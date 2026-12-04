using System;
using System.Collections.Generic;
using System.Data;
using System.Data.OleDb;
using System.IO;
using System.Reflection;
using InvoiceProjectPrototype.Main;

namespace InvoiceProjectPrototype.Items
{
    /// <summary>
    /// Business logic for the Items window.
    /// </summary>
    public class clsItemsLogic
    {
        /// <summary>
        /// Items SQL class.
        /// </summary>
        private clsItemsSQL itemsSQL = new clsItemsSQL();

        /// <summary>
        /// Connection string.
        /// </summary>
        private string sConn = @"Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + Directory.GetCurrentDirectory() + "\\Invoice.accdb";

        /// <summary>
        /// Max item code length (Access field size).
        /// </summary>
        private const int iMaxCodeLength = 4;

        /// <summary>
        /// Max description length (Access field size).
        /// </summary>
        private const int iMaxDescLength = 50;

        /// <summary>
        /// Max cost.
        /// </summary>
        private const decimal dMaxCost = 999999.99m;

        /// <summary>
        /// Retrieves all items for DataGrid.
        /// </summary>
        /// <returns>All items.</returns>
        public List<clsItem> GetAllItems()
        {
            try
            {
                List<clsItem> items = new List<clsItem>();

                // Get items from the database.
                DataTable dt = RunQuery(itemsSQL.SelectAllItems());

                // Make one item per row.
                foreach (DataRow row in dt.Rows)
                {
                    // Make a new item.
                    clsItem item = new clsItem();

                    // Fill in values from the row.
                    item.ItemCode = (string)row["ItemCode"];
                    item.ItemDesc = (string)row["ItemDesc"];
                    item.Cost = Convert.ToDecimal(row["Cost"]);

                    // Add it to the list.
                    items.Add(item);
                }

                return items;
            }
            catch (Exception ex)
            {
                throw new Exception(MethodInfo.GetCurrentMethod()?.DeclaringType?.Name + "." + MethodInfo.GetCurrentMethod()?.Name + " -> " + ex.Message);
            }
        }

        /// <summary>
        /// Adds new item.
        /// </summary>
        /// <param name="sCode">Item code.</param>
        /// <param name="sDesc">Item description.</param>
        /// <param name="sCost">Item cost.</param>
        /// <returns>Error message, or empty if added.</returns>
        public string AddItem(string sCode, string sDesc, string sCost)
        {
            try
            {
                // Remove spaces at the ends.
                sCode = sCode.Trim();
                sDesc = sDesc.Trim();

                // Code is required.
                if (sCode == "")
                {
                    return "Enter an item code.";
                }

                // Code is too long.
                if (sCode.Length > iMaxCodeLength)
                {
                    return "Item code must be " + iMaxCodeLength + " characters or less.";
                }

                // Check description and cost.
                string sError = ValidateDescAndCost(sDesc, sCost);
                if (sError != "")
                {
                    return sError;
                }

                // Code is the primary key, no duplicates.
                int iCount = GetCount(itemsSQL.SelectItemCount(Escape(sCode)));
                if (iCount > 0)
                {
                    return "Item code " + sCode + " already exists.";
                }

                // Cost was checked, safe to convert.
                decimal dCost = decimal.Parse(CleanCost(sCost));

                // Save to the database.
                RunNonQuery(itemsSQL.InsertItem(Escape(sCode), Escape(sDesc), dCost.ToString()));

                // Empty means no error.
                return "";
            }
            catch (Exception ex)
            {
                throw new Exception(MethodInfo.GetCurrentMethod()?.DeclaringType?.Name + "." + MethodInfo.GetCurrentMethod()?.Name + " -> " + ex.Message);
            }
        }

        /// <summary>
        /// Updates description and cost of item.
        /// </summary>
        /// <param name="item">Selected item.</param>
        /// <param name="sDesc">New description.</param>
        /// <param name="sCost">New cost.</param>
        /// <returns>Error message, or empty if updated.</returns>
        public string UpdateItem(clsItem item, string sDesc, string sCost)
        {
            try
            {
                // Remove spaces at the ends.
                sDesc = sDesc.Trim();

                // Check description and cost.
                string sError = ValidateDescAndCost(sDesc, sCost);
                if (sError != "")
                {
                    return sError;
                }

                // Cost checked, so safe to convert.
                decimal dCost = decimal.Parse(CleanCost(sCost));

                // Save to the database.
                RunNonQuery(itemsSQL.UpdateItem(Escape(item.ItemCode), Escape(sDesc), dCost.ToString()));

                // Empty means no error.
                return "";
            }
            catch (Exception ex)
            {
                throw new Exception(MethodInfo.GetCurrentMethod()?.DeclaringType?.Name + "." + MethodInfo.GetCurrentMethod()?.Name + " -> " + ex.Message);
            }
        }

        /// <summary>
        /// Deletes item if it isn't on any invoices.
        /// </summary>
        /// <param name="item">Selected item.</param>
        /// <returns>Error message, or empty if deleted.</returns>
        public string DeleteItem(clsItem item)
        {
            try
            {
                // Find invoices that use this item.
                DataTable dt = RunQuery(itemsSQL.SelectInvoicesWithItem(Escape(item.ItemCode)));

                // Item is on invoices, so can't be deleted.
                if (dt.Rows.Count > 0)
                {
                    // Collect the invoice numbers.
                    List<int> invoices = new List<int>();
                    foreach (DataRow row in dt.Rows)
                    {
                        invoices.Add(Convert.ToInt32(row["InvoiceNum"]));
                    }

                    // Join puts ", " between each number.
                    return "Item " + item.ItemCode + " can't be deleted. It is used on these invoices: " + string.Join(", ", invoices);
                }

                // Item is not used, so delete it.
                RunNonQuery(itemsSQL.DeleteItem(Escape(item.ItemCode)));

                // Empty means no error.
                return "";
            }
            catch (Exception ex)
            {
                throw new Exception(MethodInfo.GetCurrentMethod()?.DeclaringType?.Name + "." + MethodInfo.GetCurrentMethod()?.Name + " -> " + ex.Message);
            }
        }

        /// <summary>
        /// Validates description and cost.
        /// </summary>
        /// <param name="sDesc">Description (already trimmed).</param>
        /// <param name="sCost">Cost.</param>
        /// <returns>Error message, or empty if valid.</returns>
        private string ValidateDescAndCost(string sDesc, string sCost)
        {
            try
            {
                // Description is required.
                if (sDesc == "")
                {
                    return "Enter a description.";
                }

                // Description is too long.
                if (sDesc.Length > iMaxDescLength)
                {
                    return "Description must be " + iMaxDescLength + " characters or less.";
                }

                // Remove '$' and commas.
                string sCleanCost = CleanCost(sCost);

                // Cost is required.
                if (sCleanCost == "")
                {
                    return "Enter a cost.";
                }

                // Cost must be a number.
                decimal dCost;
                if (!decimal.TryParse(sCleanCost, out dCost))
                {
                    return "Cost must be a number.";
                }

                // Cost must be in range.
                if (dCost < 0 || dCost > dMaxCost)
                {
                    // N2 shows commas and 2 decimals.
                    return "Cost must be between 0 and " + dMaxCost.ToString("N2") + ".";
                }

                // If rounding changes it, there are too many decimals.
                if (decimal.Round(dCost, 2) != dCost)
                {
                    return "Cost can only have 2 decimal places.";
                }

                // Empty means no error.
                return "";
            }
            catch (Exception ex)
            {
                throw new Exception(MethodInfo.GetCurrentMethod()?.DeclaringType?.Name + "." + MethodInfo.GetCurrentMethod()?.Name + " -> " + ex.Message);
            }
        }

        /// <summary>
        /// Removes spaces, $, and commas from cost.
        /// </summary>
        /// <param name="sCost">Cost.</param>
        /// <returns>Cleaned cost.</returns>
        private string CleanCost(string sCost)
        {
            try
            {
                sCost = sCost.Trim();
                sCost = sCost.Replace("$", "");
                sCost = sCost.Replace(",", "");
                return sCost;
            }
            catch (Exception ex)
            {
                throw new Exception(MethodInfo.GetCurrentMethod()?.DeclaringType?.Name + "." + MethodInfo.GetCurrentMethod()?.Name + " -> " + ex.Message);
            }
        }

        /// <summary>
        /// Escapes single quotes for SQL.
        /// </summary>
        /// <param name="sValue">Text value.</param>
        /// <returns>Escaped text.</returns>
        private string Escape(string sValue)
        {
            try
            {
                // A single ' breaks SQL. Two '' means one '.
                return sValue.Replace("'", "''");
            }
            catch (Exception ex)
            {
                throw new Exception(MethodInfo.GetCurrentMethod()?.DeclaringType?.Name + "." + MethodInfo.GetCurrentMethod()?.Name + " -> " + ex.Message);
            }
        }

        /// <summary>
        /// Runs a select query.
        /// </summary>
        /// <param name="sSQL">SQL statement.</param>
        /// <returns>Results.</returns>
        private DataTable RunQuery(string sSQL)
        {
            try
            {
                DataTable dt = new DataTable();

                // Using closes the connection when done.
                using (OleDbConnection conn = new OleDbConnection(sConn))
                {
                    using (OleDbDataAdapter da = new OleDbDataAdapter(sSQL, conn))
                    {
                        // Run the query and put rows in the table.
                        da.Fill(dt);
                    }
                }

                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception(MethodInfo.GetCurrentMethod()?.DeclaringType?.Name + "." + MethodInfo.GetCurrentMethod()?.Name + " -> " + ex.Message);
            }
        }

        /// <summary>
        /// Runs an insert, update, or delete.
        /// </summary>
        /// <param name="sSQL">SQL statement.</param>
        /// <returns>Rows affected.</returns>
        private int RunNonQuery(string sSQL)
        {
            try
            {
                int iRows;

                // Using closes the connection when done.
                using (OleDbConnection conn = new OleDbConnection(sConn))
                {
                    conn.Open();

                    using (OleDbCommand cmd = new OleDbCommand(sSQL, conn))
                    {
                        // Run the SQL and get rows changed.
                        iRows = cmd.ExecuteNonQuery();
                    }
                }

                return iRows;
            }
            catch (Exception ex)
            {
                throw new Exception(MethodInfo.GetCurrentMethod()?.DeclaringType?.Name + "." + MethodInfo.GetCurrentMethod()?.Name + " -> " + ex.Message);
            }
        }

        /// <summary>
        /// Runs a COUNT query.
        /// </summary>
        /// <param name="sSQL">SQL statement.</param>
        /// <returns>Count.</returns>
        private int GetCount(string sSQL)
        {
            try
            {
                int iCount;

                // Using closes the connection when done.
                using (OleDbConnection conn = new OleDbConnection(sConn))
                {
                    conn.Open();

                    using (OleDbCommand cmd = new OleDbCommand(sSQL, conn))
                    {
                        // ExecuteScalar returns the first value of the first row.
                        iCount = Convert.ToInt32(cmd.ExecuteScalar());
                    }
                }

                return iCount;
            }
            catch (Exception ex)
            {
                throw new Exception(MethodInfo.GetCurrentMethod()?.DeclaringType?.Name + "." + MethodInfo.GetCurrentMethod()?.Name + " -> " + ex.Message);
            }
        }
    }
}
