using System;
using System.Collections.Generic;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using System.Data;

namespace InvoiceProjectPrototype.Search
{
    /// <summary>
    /// Interaction logic for wndSearch.xaml
    /// </summary>
    public partial class wndSearch : Window
    {
        /// <summary>
        /// handles search functionality
        /// </summary>
        private readonly clsSearchLogic searchLogic;
        /// <summary>
        /// Loading flag
        /// </summary>
        private bool isLoading = true;
        /// <summary>
        /// Variable to store the invoice selected by the user
        /// </summary>
        public int? SelectedInvoiceID { get; private set; }
        public wndSearch()
        {
            InitializeComponent();
            searchLogic = new clsSearchLogic();
            try
            {
                LoadInvoices();
                LoadFilters();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading invoices: " + ex.Message);
            }
            finally
            {
                isLoading = false;
            }
        }
        /// <summary>
        /// Loads invoices
        /// </summary>
        private void LoadInvoices()
        {
            dgInvoices.ItemsSource = searchLogic.LoadInvoices().DefaultView;
        }
        /// <summary>
        /// Loads the filter combo box
        /// </summary>
        private void LoadFilters()
        {
            cmbInvoiceNum.DisplayMemberPath = "InvoiceNum";
            cmbInvoiceNum.SelectedValuePath = "InvoiceNum";
            cmbInvoiceNum.ItemsSource = AddEmptyOption(searchLogic.LoadInvoiceNumbers());
            cmbInvoiceDate.DisplayMemberPath = "InvoiceDay";
            cmbInvoiceDate.SelectedValuePath = "InvoiceDay";
            cmbInvoiceDate.ItemsSource = AddEmptyOption(searchLogic.LoadInvoiceDates());
            cmbTotalCost.DisplayMemberPath = "TotalCost";
            cmbTotalCost.SelectedValuePath = "TotalCost";
            cmbTotalCost.ItemsSource = AddEmptyOption(searchLogic.LoadTotalCharges());
            cmbInvoiceNum.SelectedIndex = 0;
            cmbInvoiceDate.SelectedIndex = 0;
            cmbTotalCost.SelectedIndex = 0;
        }
        /// <summary>
        /// Filter the invoice
        /// </summary>
        private void FilterInvoices()
        {
            int? invoiceNumber = null;
            DateTime? invoiceDate = null;
            decimal? totalCharge = null;
            if (cmbInvoiceNum.SelectedValue != null && cmbInvoiceNum.SelectedValue != DBNull.Value)
            {
                invoiceNumber = Convert.ToInt32(cmbInvoiceNum.SelectedValue);
            }
            if (cmbInvoiceDate.SelectedValue != null && cmbInvoiceDate.SelectedValue != DBNull.Value)
            {
                invoiceDate = Convert.ToDateTime(cmbInvoiceDate.SelectedValue);
            }
            if (cmbTotalCost.SelectedValue != null && cmbTotalCost.SelectedValue != DBNull.Value)
            {
                totalCharge = Convert.ToDecimal(cmbTotalCost.SelectedValue);
            }
            dgInvoices.ItemsSource = searchLogic.FilterInvoices(invoiceNumber,invoiceDate,totalCharge).DefaultView;
            dgInvoices.SelectedIndex = -1;
        }
        /// <summary>
        /// Updates the results when combo box is changed
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void Filter_SelectionChanged(
            object sender, SelectionChangedEventArgs e)
        {
            if (isLoading)
            {
                return;
            }

            try
            {
                FilterInvoices();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error filtering invoices: " + ex.Message);
            }
        }

        /// <summary>
        /// Provides visual feedback when an invoice is selected.
        /// </summary>
        private void dgInvoices_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (lblSelectedInvoice == null || btnSelect == null)
            {
                return;
            }

            if (dgInvoices.SelectedItem is DataRowView selectedRow)
            {
                int invoiceNumber = Convert.ToInt32(selectedRow["InvoiceNum"]);
                lblSelectedInvoice.Content = "Selected Invoice: #" + invoiceNumber;
                lblSelectedInvoice.Foreground = Brushes.RoyalBlue;
                btnSelect.IsEnabled = true;
            }
            else
            {
                lblSelectedInvoice.Content = "No invoice selected";
                lblSelectedInvoice.Foreground = Brushes.Gray;
                btnSelect.IsEnabled = false;
            }
        }

        /// <summary>
        /// Handles Invoice selection
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void btnSelect_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (dgInvoices.SelectedItem is DataRowView selectedRow)
                {
                    SelectedInvoiceID = Convert.ToInt32(selectedRow["InvoiceNum"]);
                    DialogResult = true;
                }
                else
                {
                    MessageBox.Show("Please select an invoice.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error selecting invoice: " + ex.Message);
            }

        }
        /// <summary>
        /// Helper method to add a
        /// </summary>
        /// <param name="table"></param>
        /// <returns></returns>
        private DataView AddEmptyOption(DataTable table)
        {
            DataRow emptyRow = table.NewRow();
            table.Rows.InsertAt(emptyRow, 0);
            return table.DefaultView;
        }
        /// <summary>
        /// Handles Cancel method listener.
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void btnCancel_Click(object sender, RoutedEventArgs e)
        {
            SelectedInvoiceID = null;
            DialogResult = false;
        }
        /// <summary>
        /// Clear search filters
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void btnClear_Click(object sender, RoutedEventArgs e)
        {
            isLoading = true;

            try
            {
                cmbInvoiceNum.SelectedIndex = 0;
                cmbInvoiceDate.SelectedIndex = 0;
                cmbTotalCost.SelectedIndex = 0;
                LoadInvoices();
                dgInvoices.SelectedIndex = -1;
                SelectedInvoiceID = null;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error clearing filters: " + ex.Message);
            }
            finally
            {
                isLoading = false;
            }
        }
    }
}
