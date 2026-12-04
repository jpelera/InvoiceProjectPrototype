using System;
using System.Reflection;

namespace InvoiceProjectPrototype.Items
{
    /// <summary>
    /// SQL statements for the Items window.
    /// </summary>
    public class clsItemsSQL
    {
        /// <summary>
        /// Retrieves all items.
        /// </summary>
        /// <returns>All items.</returns>
        public string SelectAllItems()
        {
            try
            {
                // Get all items, sorted by code.
                string sSQL = "SELECT ItemCode, ItemDesc, Cost FROM ItemDesc ORDER BY ItemCode";
                return sSQL;
            }
            catch (Exception ex)
            {
                throw new Exception(MethodInfo.GetCurrentMethod()?.DeclaringType?.Name + "." + MethodInfo.GetCurrentMethod()?.Name + " -> " + ex.Message);
            }
        }

        /// <summary>
        /// Counts items with a code.
        /// </summary>
        /// <param name="sItemCode">Item code.</param>
        /// <returns>Count of items with code.</returns>
        public string SelectItemCount(string sItemCode)
        {
            try
            {
                // Zero means the code is not used yet.
                string sSQL = "SELECT COUNT(*) FROM ItemDesc WHERE ItemCode = '" + sItemCode + "'";
                return sSQL;
            }
            catch (Exception ex)
            {
                throw new Exception(MethodInfo.GetCurrentMethod()?.DeclaringType?.Name + "." + MethodInfo.GetCurrentMethod()?.Name + " -> " + ex.Message);
            }
        }

        /// <summary>
        /// Retrieves the distinct invoices an item is used on.
        /// </summary>
        /// <param name="sItemCode">Item code.</param>
        /// <returns>Invoice numbers that use item.</returns>
        public string SelectInvoicesWithItem(string sItemCode)
        {
            try
            {
                // DISTINCT lists each invoice once.
                string sSQL = "SELECT DISTINCT InvoiceNum FROM LineItems WHERE ItemCode = '" + sItemCode + "' ORDER BY InvoiceNum";
                return sSQL;
            }
            catch (Exception ex)
            {
                throw new Exception(MethodInfo.GetCurrentMethod()?.DeclaringType?.Name + "." + MethodInfo.GetCurrentMethod()?.Name + " -> " + ex.Message);
            }
        }

        /// <summary>
        /// Inserts new item.
        /// </summary>
        /// <param name="sItemCode">Item code.</param>
        /// <param name="sItemDesc">Item description.</param>
        /// <param name="sCost">Item cost.</param>
        /// <returns>Insert statement.</returns>
        public string InsertItem(string sItemCode, string sItemDesc, string sCost)
        {
            try
            {
                // Text goes in quotes.
                string sSQL = "INSERT INTO ItemDesc (ItemCode, ItemDesc, Cost) VALUES ('" + sItemCode + "', '" + sItemDesc + "', " + sCost + ")";
                return sSQL;
            }
            catch (Exception ex)
            {
                throw new Exception(MethodInfo.GetCurrentMethod()?.DeclaringType?.Name + "." + MethodInfo.GetCurrentMethod()?.Name + " -> " + ex.Message);
            }
        }

        /// <summary>
        /// Updates item's description and cost.
        /// </summary>
        /// <param name="sItemCode">Item code.</param>
        /// <param name="sItemDesc">New description.</param>
        /// <param name="sCost">New cost.</param>
        /// <returns>Update statement.</returns>
        public string UpdateItem(string sItemCode, string sItemDesc, string sCost)
        {
            try
            {
                // Code is not changed. It is only used to find the item.
                string sSQL = "UPDATE ItemDesc SET ItemDesc = '" + sItemDesc + "', Cost = " + sCost + " WHERE ItemCode = '" + sItemCode + "'";
                return sSQL;
            }
            catch (Exception ex)
            {
                throw new Exception(MethodInfo.GetCurrentMethod()?.DeclaringType?.Name + "." + MethodInfo.GetCurrentMethod()?.Name + " -> " + ex.Message);
            }
        }

        /// <summary>
        /// Deletes item.
        /// </summary>
        /// <param name="sItemCode">Item code.</param>
        /// <returns>Delete statement.</returns>
        public string DeleteItem(string sItemCode)
        {
            try
            {
                string sSQL = "DELETE FROM ItemDesc WHERE ItemCode = '" + sItemCode + "'";
                return sSQL;
            }
            catch (Exception ex)
            {
                throw new Exception(MethodInfo.GetCurrentMethod()?.DeclaringType?.Name + "." + MethodInfo.GetCurrentMethod()?.Name + " -> " + ex.Message);
            }
        }
    }
}
