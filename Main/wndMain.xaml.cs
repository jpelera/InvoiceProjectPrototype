using InvoiceProjectPrototype.Search;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace InvoiceProjectPrototype.Main
{
    /// <summary>
    /// Interaction logic for wndMain.xaml
    /// </summary>
    public partial class wndMain : Window
    {
        private clsMainLogic MainLogic = new clsMainLogic();
        private ObservableCollection<clsItem> InvoiceItems = new ObservableCollection<clsItem>();
        
        // used to track if currently editing
        private bool IsEditMode = false;
        
        public wndMain()
        {
            InitializeComponent();
            DataGridInvoiceItems.ItemsSource = InvoiceItems;
            ComboItemSelection.ItemsSource = MainLogic.GetAllItems();
            SetLocked(true);
        }

        private void StartNewInvoice()
        {
            IsEditMode = false;
            TextInvoiceNumber.Text = "TBD";
            PickerInvoiceDate.SelectedDate = null;
            ComboItemSelection.SelectedIndex = -1;
            TextItemCost.Clear();
            InvoiceItems.Clear();
            UpdateTotal();
            SetLocked(false);
        }

        // updates the total
        private void UpdateTotal()
        {
            TextTotalCost.Text = "Total: " + MainLogic.GetTotalCost(InvoiceItems).ToString("C");
        }
        
        // helps control menu options so I don't have to write this out every time
        private void SetLocked(bool Locked)
        {
            PickerInvoiceDate.IsEnabled = !Locked;
            ComboItemSelection.IsEnabled = !Locked;
            ButtonAddItem.IsEnabled = !Locked;
            ButtonSaveInvoice.IsEnabled = !Locked;
            MenuMain.IsEnabled = Locked;
            DataGridInvoiceItems.Columns[3].Visibility = Locked ? Visibility.Collapsed : Visibility.Visible;
            ButtonEditInvoice.IsEnabled = Locked && TextInvoiceNumber.Text != "TBD";
        }

        // used for loading invoices, mostly for passing between windows
        private void LoadInvoice(int id)
        {
            clsInvoice? inv = MainLogic.GetInvoice(id);
            if (inv == null)
            {
                // error check
                return;
            }

            // load data if it exists
            TextInvoiceNumber.Text = inv.InvoiceNum.ToString();
            PickerInvoiceDate.SelectedDate = inv.InvoiceDate;
            InvoiceItems.Clear();
            foreach (var item in inv.LineItems) InvoiceItems.Add(item);

            UpdateTotal();
            IsEditMode = false;
            SetLocked(true);
        }

        // this will call the search window
        private void MenuSearchForInvoice_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                wndSearch searchWindow = new wndSearch();
                searchWindow.Owner = this;

                if (searchWindow.ShowDialog() == true)
                {
                    if (searchWindow.SelectedInvoiceID.HasValue)
                    {
                        int invoiceID = searchWindow.SelectedInvoiceID.Value;
                        LoadInvoice(invoiceID);
                    }
                }
            }
            catch (Exception)
            {
                throw new Exception("Error calling search window");
            }
        }

        // this will call the items window
        private void MenuManageItems_Click(object sender, RoutedEventArgs e)
        {
            InvoiceProjectPrototype.Items.wndItems ItemsWindow = new InvoiceProjectPrototype.Items.wndItems();
            ItemsWindow.Owner = this;
            ItemsWindow.ShowDialog();

            // Items window sets bItemsChanged to true if items were added, edited, or deleted.
            if (ItemsWindow.bItemsChanged)
            {
                // Reload items combo box and current invoice's items.
                ComboItemSelection.ItemsSource = MainLogic.GetAllItems();
                TextItemCost.Clear();
                if (int.TryParse(TextInvoiceNumber.Text, out int id))
                {
                    LoadInvoice(id);
                }
            }
        }

        // show item default cost when selection is changed
        private void ComboItemSelection_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            try
            {
                TextItemCost.Text = (ComboItemSelection.SelectedItem is clsItem item) ? item.Cost.ToString("C") : "";
            }
            catch (Exception)
            {
                throw new Exception("Error when changing selection");
            }
        }

        // adds the item to the invoice and update total
        private void ButtonAddItem_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (ComboItemSelection.SelectedItem is not clsItem item)
                {
                    // error check
                    return;
                }

                InvoiceItems.Add(new clsItem { ItemCode = item.ItemCode, ItemDesc = item.ItemDesc, Cost = item.Cost });
                UpdateTotal();
            }
            catch (Exception)
            {
                throw new Exception("Error adding new item");
            }
        }

        // delected selected row's item then updates total
        private void ButtonRemoveItem_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (sender is Button btn && btn.DataContext is clsItem item)
                {
                    InvoiceItems.Remove(item);
                    UpdateTotal();
                }
            }
            catch (Exception)
            {
                throw new Exception("Error deleting item");
            }
        }

        // reset the form and create a new invoice
        private void ButtonNewInvoice_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                IsEditMode = false;
                TextInvoiceNumber.Text = "TBD";
                PickerInvoiceDate.SelectedDate = null;
                ComboItemSelection.SelectedIndex = -1;
                TextItemCost.Clear();
                InvoiceItems.Clear();
                UpdateTotal();
                SetLocked(false);
            }
            catch (Exception)
            {
                throw new Exception("Error creating new invoice");
            }
        }

        // unlocks the current invoice for editing
        private void ButtonEditInvoice_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                IsEditMode = true;
                SetLocked(false);
            }
            catch (Exception)
            {
                throw new Exception("Error trying to edit invoice");
            }
        }

        // saves the invoice and displays it or updates an existing invoice
        private void ButtonSaveInvoice_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                // error if there's no date or items
                if (!PickerInvoiceDate.SelectedDate.HasValue || InvoiceItems.Count == 0)
                {
                    MessageBox.Show("Please enter a date and add at least one item.");
                    return;
                }

                DateTime date = PickerInvoiceDate.SelectedDate.Value;
                if (!IsEditMode)
                {
                    // insert new invoice
                    TextInvoiceNumber.Text = MainLogic.SaveNewInvoice(date, InvoiceItems).ToString();
                }
                else
                {
                    // update existing invoice
                    MainLogic.UpdateInvoice(int.Parse(TextInvoiceNumber.Text), date, InvoiceItems);
                }

                IsEditMode = false;
                SetLocked(true);
            }
            catch (Exception)
            {
                throw new Exception("Error updating invoice");
            }
        }
    }
}
