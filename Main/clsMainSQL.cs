using System;
using System.Collections.Generic;
using System.Text;
using System.Windows.Data;

namespace InvoiceProjectPrototype.Main
{
    // holds all the SQL queries
    public class clsMainSQL
    {
        // updates total cost of an existing invoice
        public string UpdateInvoiceTotalCost(int InvoiceNum, decimal TotalCost)
        {
            return $"UPDATE Invoices SET TotalCost = {TotalCost} WHERE InvoiceNum = {InvoiceNum}";
        }

        // updates InvoiceDate and TotalCost when exiting an existing invoice
        public string UpdateInvoice(int InvoiceNum, string InvoiceDate, decimal TotalCost)
        {
            return $"UPDATE Invoices SET InvoiceDate = #{InvoiceDate}#, TotalCost = {TotalCost} WHERE InvoiceNum = {InvoiceNum}";
        }

        // inserts a line item into the LineItems table.
        public string InsertLineItem(int InvoiceNum, int LineItemNum, string ItemCode)
        {
            return $"INSERT INTO LineItems (InvoiceNum, LineItemNum, ItemCode) Values ({InvoiceNum}, {LineItemNum}, '{ItemCode}')";
        }

        // inserts a new invoice into the Invoices table.
        public string InsertInvoice(string InvoiceDate, decimal TotalCost)
        {
            return $"INSERT INTO Invoices (InvoiceDate, TotalCost) Values (#{InvoiceDate}#, {TotalCost})";
        }

        // retrieves invoice header details for a given InvoiceNum.
        public string SelectInvoiceByID(int InvoiceNum)
        {
            return $"SELECT InvoiceNum, InvoiceDate, TotalCost FROM Invoices WHERE InvoiceNum = {InvoiceNum}";
        }

        // retrieves all available items from ItemDesc for the dropdown box.
        public string SelectAllItems()
        {
            return "select ItemCode, ItemDesc, Cost from ItemDesc";
        }

        // retrieves all line items for a specific invoice joined with ItemDesc.
        public string SelectLineItemsByInvoiceID(int InvoiceNum)
        {
            return $"SELECT LineItems.ItemCode, ItemDesc.ItemDesc, ItemDesc.Cost " +
                   $"FROM LineItems, ItemDesc " +
                   $"Where LineItems.ItemCode = ItemDesc.ItemCode And LineItems.InvoiceNum = {InvoiceNum}";
        }

        // deletes all line items associated with a specific invoice.
        public string DeleteLineItemsByInvoiceID(int InvoiceNum)
        {
            return $"DELETE FROM LineItems WHERE InvoiceNum = {InvoiceNum}";
        }

        // calls back the auto-generated InvoiceNum after inserting a new invoice.
        public string SelectMaxInvoiceNum()
        {
            return "SELECT MAX(InvoiceNum) FROM Invoices";
        }


    }
}
