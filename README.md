--Restaurant POS System

A desktop POS(point-of-sale) application for a small restaurant, built with C# / Windows Forms & Microsoft SQL Server LocalDB. 
Staff can build an order from a categorized menu, take cash or card payment, and keep a permanent record of every sale in a SQL Server database.

--Features

**Categorized menu:** 30 products across Food, Beverages, Soup and Desserts, each shown as a clickable button.(Menu items can be increased on demand.)
**Order management:** add items, increase (+) or decrease (-) the quantity of the selected line, and see the running total update live. Removing the last unit of an item removes the line.
**Order limit:** a customer can order at most 5 of the same item, with a warning if that is exceeded.
**Cash payment:** enter the cash given by the customer, and the app shows the change to hand back. It warns if the amount is missing, invalid or not enough.
**Card payment:** completes the order in one click.
**Optional customer name:** save it to lock the field, and press Edit to change it again.
**Database storage:** every completed order is saved with customer name, total, date and payment method.
**All Time Orders:** a button that opens a read-only table of every saved order, newest first.

--Run the release

Make sure **SQL Server LocalDB** is installed (it comes with Visual Studio, or can be installed with the SQL Server Express LocalDB installer).
Set up the database (see below).
Download the latest release from the **Releases** page, extract it and run `POS_System.exe`.

--Or

Visual Studio with the **.NET desktop development** workload
SQL Server LocalDB (included with the workload above)
Clone the repository.
Set up the database (see below).
Open the solution in Visual Studio. NuGet packages are restored automatically.
Press **F5** to run.

## Database setup

The application stores orders in a database called `Restaurant`. The database itself is not included in this repository, so create it once with the provided script:

Open SQL Server Management Studio, or the **SQL Server Object Explorer** in Visual Studio.
Connect to `(localdb)\MSSQLLocalDB`.
Open `RestaurantDB.sql` and run it.
Or copy the commands in `RestaurantDB.sql` paste on SSMS.

The script can be run more than once safely. If your SQL Server instance has a different name, change the connection string in `OrderRepo.cs`.

--Notes

The connection uses Windows authentication, so no passwords are stored in the code.
