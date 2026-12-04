using System;
using System.IO;
using System.Reflection;
using System.Windows;
using System.Windows.Controls;
using InvoiceProjectPrototype.Main;

namespace InvoiceProjectPrototype.Items
{
    /// <summary>
    /// Interaction logic for wndItems.xaml.
    /// </summary>
    public partial class wndItems : Window
    {
        /// <summary>
        /// Items logic class.
        /// </summary>
        private clsItemsLogic itemsLogic = new clsItemsLogic();

        /// <summary>
        /// Set to true when an item is added, edited, or deleted.
        /// Main opens this window with ShowDialog(), then reads this variable after it closes.
        /// If true, Main reloads its items combo box and current invoice's items.
        /// </summary>
        public bool bItemsChanged = false;

        /// <summary>
        /// Constructor.
        /// </summary>
        public wndItems()
        {
            try
            {
                InitializeComponent();

                // Fill the grid.
                LoadItems();
            }
            catch (Exception ex)
            {
                HandleError(MethodInfo.GetCurrentMethod()?.DeclaringType?.Name ?? "", MethodInfo.GetCurrentMethod()?.Name ?? "", ex.Message);
            }
        }

        /// <summary>
        /// Loads all items into DataGrid and clears form.
        /// </summary>
        private void LoadItems()
        {
            try
            {
                // Show the list in the grid.
                dgItems.ItemsSource = itemsLogic.GetAllItems();
                ClearForm();
            }
            catch (Exception ex)
            {
                throw new Exception(MethodInfo.GetCurrentMethod()?.DeclaringType?.Name + "." + MethodInfo.GetCurrentMethod()?.Name + " -> " + ex.Message);
            }
        }

        /// <summary>
        /// Clears textboxes and switches to add mode.
        /// </summary>
        private void ClearForm()
        {
            try
            {
                // Unselect the row.
                dgItems.SelectedItem = null;

                // Empty the textboxes.
                txtItemCode.Clear();
                txtDescription.Clear();
                txtCost.Clear();

                SetEditMode(false);
            }
            catch (Exception ex)
            {
                throw new Exception(MethodInfo.GetCurrentMethod()?.DeclaringType?.Name + "." + MethodInfo.GetCurrentMethod()?.Name + " -> " + ex.Message);
            }
        }

        /// <summary>
        /// Switches between add and edit mode.
        /// Code is read only when editing.
        /// </summary>
        /// <param name="bEditing">True if editing.</param>
        private void SetEditMode(bool bEditing)
        {
            try
            {
                if (bEditing)
                {
                    // Code is the primary key, so it can't change.
                    txtItemCode.IsReadOnly = true;
                    btnAdd.IsEnabled = false;
                    btnEdit.IsEnabled = true;
                    btnDelete.IsEnabled = true;
                }
                else
                {
                    // Adding a new item.
                    txtItemCode.IsReadOnly = false;
                    btnAdd.IsEnabled = true;
                    btnEdit.IsEnabled = false;
                    btnDelete.IsEnabled = false;
                }
            }
            catch (Exception ex)
            {
                throw new Exception(MethodInfo.GetCurrentMethod()?.DeclaringType?.Name + "." + MethodInfo.GetCurrentMethod()?.Name + " -> " + ex.Message);
            }
        }

        /// <summary>
        /// Fills textboxes with selected item.
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void dgItems_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            try
            {
                // Selection is null when the grid is cleared.
                if (dgItems.SelectedItem != null)
                {
                    // Each row is a clsItem.
                    clsItem item = (clsItem)dgItems.SelectedItem;

                    // Show it in the textboxes.
                    txtItemCode.Text = item.ItemCode;
                    txtDescription.Text = item.ItemDesc;
                    txtCost.Text = item.Cost.ToString("0.00");

                    SetEditMode(true);
                }
            }
            catch (Exception ex)
            {
                HandleError(MethodInfo.GetCurrentMethod()?.DeclaringType?.Name ?? "", MethodInfo.GetCurrentMethod()?.Name ?? "", ex.Message);
            }
        }

        /// <summary>
        /// Adds a new item.
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void btnAdd_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                // Logic checks and saves it.
                string sError = itemsLogic.AddItem(txtItemCode.Text, txtDescription.Text, txtCost.Text);

                // Show the problem and stop.
                if (sError != "")
                {
                    MessageBox.Show(sError, "Add Item", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                // Tell Main to reload.
                bItemsChanged = true;

                // Refresh the grid.
                LoadItems();
            }
            catch (Exception ex)
            {
                HandleError(MethodInfo.GetCurrentMethod()?.DeclaringType?.Name ?? "", MethodInfo.GetCurrentMethod()?.Name ?? "", ex.Message);
            }
        }

        /// <summary>
        /// Saves changes to selected item.
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void btnEdit_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                // A row must be selected.
                if (dgItems.SelectedItem == null)
                {
                    MessageBox.Show("Select an item to edit.", "Save Changes", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                clsItem item = (clsItem)dgItems.SelectedItem;

                // Logic checks and saves it.
                string sError = itemsLogic.UpdateItem(item, txtDescription.Text, txtCost.Text);

                // Show the problem and stop.
                if (sError != "")
                {
                    MessageBox.Show(sError, "Save Changes", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                // Tell Main to reload.
                bItemsChanged = true;

                // Refresh the grid.
                LoadItems();
            }
            catch (Exception ex)
            {
                HandleError(MethodInfo.GetCurrentMethod()?.DeclaringType?.Name ?? "", MethodInfo.GetCurrentMethod()?.Name ?? "", ex.Message);
            }
        }

        /// <summary>
        /// Deletes selected item.
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void btnDelete_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                // A row must be selected.
                if (dgItems.SelectedItem == null)
                {
                    return;
                }

                clsItem item = (clsItem)dgItems.SelectedItem;

                // Ask before deleting.
                MessageBoxResult result = MessageBox.Show("Delete item " + item.ItemCode + "?", "Delete Item", MessageBoxButton.YesNo, MessageBoxImage.Question);
                if (result != MessageBoxResult.Yes)
                {
                    return;
                }

                // Logic checks and deletes it.
                string sError = itemsLogic.DeleteItem(item);

                // Show the problem and stop.
                if (sError != "")
                {
                    MessageBox.Show(sError, "Delete Item", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                // Tell Main to reload.
                bItemsChanged = true;

                // Refresh the grid.
                LoadItems();
            }
            catch (Exception ex)
            {
                HandleError(MethodInfo.GetCurrentMethod()?.DeclaringType?.Name ?? "", MethodInfo.GetCurrentMethod()?.Name ?? "", ex.Message);
            }
        }

        /// <summary>
        /// Clears form to add a new item.
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void btnClear_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                ClearForm();
            }
            catch (Exception ex)
            {
                HandleError(MethodInfo.GetCurrentMethod()?.DeclaringType?.Name ?? "", MethodInfo.GetCurrentMethod()?.Name ?? "", ex.Message);
            }
        }

        /// <summary>
        /// Closes window and returns to Main.
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void btnClose_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                this.Close();
            }
            catch (Exception ex)
            {
                HandleError(MethodInfo.GetCurrentMethod()?.DeclaringType?.Name ?? "", MethodInfo.GetCurrentMethod()?.Name ?? "", ex.Message);
            }
        }

        /// <summary>
        /// Shows error to user.
        /// </summary>
        /// <param name="sClass">Class name.</param>
        /// <param name="sMethod">Method name.</param>
        /// <param name="sMessage">Error message.</param>
        private void HandleError(string sClass, string sMethod, string sMessage)
        {
            try
            {
                MessageBox.Show(sClass + "." + sMethod + " -> " + sMessage, "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
            catch (Exception ex)
            {
                // MessageBox failed, so write to a file.
                File.AppendAllText(@"C:\Error.txt", Environment.NewLine + "HandleError Exception: " + ex.Message);
            }
        }
    }
}
