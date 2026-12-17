# CS3280 Group Assignment

## My part of the assignment: Invoice Search Window


### What This Does

This is my part of the group project. The Search window: wndSearch lets users look up existing invoices from the Access database. Users can filter invoices by ID, date, or total cost, see the results in a table, and select an invoice to send back to the main window.
- Built with: C#, WPF/XAML, and Microsoft Access/OleDb
- Namespace: Search

### How It Connects to the Rest of the Project

- Database: Uses clsDataAccess to pull records from Invoice.mdb, which needs to be in the bin\Debug folder.
- Main Window: Opens from the main window. When the user clicks a row in the DataGrid and hits Select Invoice, it grabs the InvoiceNum so the main window can load that invoice.

### Features

- Live Filtering: Picking an Invoice ID, Date, or Total Cost automatically updates the DataGrid using filterGrid().
- Auto-Filled Dropdowns: When the window opens, it pulls all unique Invoice IDs and Total Costs from the database to fill the combo boxes.
- Clear Selection Button: Resets all the dropdowns, clears the date picker, and empties the grid.
- Error Handling: All methods use try/catch blocks and pop up a MessageBox showing the class and method name if something breaks.

### My Files

- wndSearch.xaml & wndSearch.xaml.cs — The UI layout and button/dropdown event handlers.
- clsSearchLogic.cs — Handles the logic between the UI and the database, returning lists of Invoice objects and dropdown values.
- clsSearchSQL.cs — Builds the SQL SELECT queries based on whatever filters are picked.
- Invoice.cs — Simple class to hold an invoice's ID, date, and total cost.
- clsDataAccess.cs — Connects to Invoice.mdb and runs the SQL queries.

### Setup Notes

- Make sure Invoice.mdb is in the project's output folder bin\Debug.
- Since this uses Microsoft.Jet.OLEDB.4.0, the project needs to run in x86 mode so Visual Studio doesn't throw a database provider error.
