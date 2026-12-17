using System.Data;
using System.Reflection;
using System.Windows;
using System.Windows.Controls;

namespace Search
{
    /// <summary>
    /// Interaction logic for wndSearch.xaml
    /// </summary>
    public partial class wndSearch : Window
    {
        /// <summary>
        /// Business logic used to search and retrieve invoice data.
        /// </summary>
        clsSearchLogic searchLogic = new clsSearchLogic();

        /// <summary>
        /// Initializes a new instance of wndSearch window and populates the filter combo boxes.
        /// </summary>
        public wndSearch()
        {
            InitializeComponent();
            InvoiceIDComboBox.ItemsSource = searchLogic.getDistinctValues<string>("InvoiceNum");
            InvoiceTotalCostComboBox.ItemsSource = searchLogic.getDistinctValues<double>("TotalCost");
            
        }

        /// <summary>
        /// Handles the click event for the Select Invoice button, retrieving the selected invoice number from the data grid.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The event data.</param>
        private void SelectInvoiceButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (InvoicesDataGrid.SelectedItem != null)
                {
                    DataRowView selectedRow = (DataRowView)InvoicesDataGrid.SelectedItem;
                    string invoiceNum = selectedRow["InvoiceNum"].ToString();
                    //Save for main window to read somehow, this is the button clicked when reading the invoice.
                }
                else
                {

                }
            }
            catch (Exception ex)
            {
                HandleError(MethodInfo.GetCurrentMethod().DeclaringType.Name, MethodInfo.GetCurrentMethod().Name, ex.Message);
            }
        }

        /// <summary>
        /// Filters the invoices data grid based on the selected invoice ID, date, and total cost.
        /// </summary>
        public void filterGrid()
        {
            string sID = (InvoiceIDComboBox.SelectedValue != null ? InvoiceIDComboBox.SelectedValue.ToString() : "");
            string sDate = (InvoiceDatePicker.SelectedDate != null ? InvoiceDatePicker.SelectedDate.Value.ToShortDateString() : "");
            double dTotal = Convert.ToDouble(InvoiceTotalCostComboBox.SelectedValue != null ? InvoiceTotalCostComboBox.SelectedValue : -1);
            InvoicesDataGrid.ItemsSource = searchLogic.getInvoices(sID, sDate, dTotal);
        }

        /// <summary>
        /// Handles selection changes in the Invoice ID combo box by refreshing the filtered data grid.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The event data.</param>
        private void ComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            try
            {
                filterGrid();
            }
            catch (Exception ex)
            {
                HandleError(MethodInfo.GetCurrentMethod().DeclaringType.Name, MethodInfo.GetCurrentMethod().Name, ex.Message);
            }
        }

        /// <summary>
        /// Handles selection changes in the Invoice Total Cost combo box by refreshing the filtered data grid.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The event data.</param>
        private void InvoiceTotalCostComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            try
            {
                filterGrid();
            }
            catch (Exception ex)
            {
                HandleError(MethodInfo.GetCurrentMethod().DeclaringType.Name, MethodInfo.GetCurrentMethod().Name, ex.Message);
            }
        }

        /// <summary>
        /// Handles date selection changes in the Invoice Date picker by refreshing the filtered data grid.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The event data.</param>
        private void InvoiceDatePicker_SelectedDateChanged(object sender, SelectionChangedEventArgs e)
        {
            try
            {
                filterGrid();
            }
            catch (Exception ex)
            {
                HandleError(MethodInfo.GetCurrentMethod().DeclaringType.Name, MethodInfo.GetCurrentMethod().Name, ex.Message);
            }
        }

        /// <summary>
        /// Clears all selected filter inputs and resets the invoices data grid.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The event data.</param>
        private void ClearSelectionButton_Click(object sender, RoutedEventArgs e)
        {
            InvoiceIDComboBox.SelectedIndex = -1;
            InvoiceDatePicker.SelectedDate = null;
            InvoiceTotalCostComboBox.SelectedIndex = -1;
            InvoicesDataGrid.ItemsSource = null;
        }

        /// <summary>
        /// Error handling that catches exceptions and displays an alert message box.
        /// </summary>
        /// <param name="className">The name of the class where the exception originated.</param>
        /// <param name="methodName">The name of the method where the exception originated.</param>
        /// <param name="message">The exception error message string.</param>
        private void HandleError(string className, string methodName, string message)
        {
            MessageBox.Show($"Error in {className}.{methodName}: {message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }
}
