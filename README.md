# KMOManager · C# and WPF

**2022 · VDAB · .NET** → [2026 · HOGENT · Java](https://github.com/tommiec/KMOManager-Java)

I built this Windows application during my VDAB .NET training in 2022. It helps a small business manage stock, process orders and issue PDF invoices. *KMO* is the Dutch abbreviation for a small or medium-sized business.

Four years later, I revisited inventory management in my second year of Applied Computer Science at HOGENT. The [Java project](https://github.com/tommiec/KMOManager-Java) is a technical showcase, not a rebuild of this application. I chose a smaller scope, clothing and accessories, to work it out with care. It remains private during assessment.

## How my approach changed

1. **Stock validation.** In [UpdateStock](KMOManager/OrderManagement.xaml.cs#L109-L116), the order screen subtracts one even when an item is sold out. In Java, the product checks each adjustment. Stock can reach zero but cannot go below it.
2. **Automated tests.** The original application has no automated tests. In Java, I test what happens when someone requests six shirts and only five are available. JUnit checks that the request fails and all five shirts remain in stock.
3. **Database access.** The WPF screens create their own [Entity Framework contexts](KMOManager/Context.cs). In Java, the inventory manager receives a data access interface through its constructor. This lets me test reports with sample data supplied by Mockito.
4. **Reporting.** The original LINQ queries group sales by product. The Java report groups stock by category. Two shirt sizes with 10 and 15 units contribute 25 shirts to the same total.
5. **Product types and prices.** One [Product](KMOManager/Product.cs) class covers every item in this version. In Java, clothing requires a size and accessories require a type. I also switched from `double` to `BigDecimal` for prices.

## Follow a sale

1. Warehouse staff enter the product details, price and stock in [Product Management](KMOManager/ProductManagement.xaml.cs).
2. Sales staff select a customer and products in [Order Management](KMOManager/OrderManagement.xaml.cs). The screen records the order, updates stock and calculates 21% VAT. Staff can export the invoice to PDF.
3. [Data Overview](KMOManager/DataOverview.xaml.cs) shows which products sold most and least often.

## Run locally

Use Windows, Visual Studio with the .NET desktop development workload, the .NET 6 SDK and SQL Server. The application uses WPF, Entity Framework Core 6 and Syncfusion PDF.

Use fictional data and a disposable password. The login code compares passwords in plain text.

1. Set `KMOMANAGER_CONNECTION_STRING` before opening Visual Studio. For LocalDB, use `Server=(localdb)\MSSQLLocalDB;Database=KMOManager;Integrated Security=True;`.
2. Open [KMOManager.sln](KMOManager.sln), restore NuGet packages and select KMOManager as the startup project.
3. Run `Update-Database` in the Package Manager Console to apply the [initial migration](KMOManager/Migrations/20220608095217_initial.cs).
4. Add a test employee to `Employees`. Supply a first name, last name, email and password. Set `Role = 0`, `IsActive = 1` and `LastSeen` to the current time.
5. Start the app and sign in with that account.

## Archive notes

The original Git bundle contained one commit dated 9 June 2022. I kept its date, author name and message. I moved the database connection string to an environment variable and used my GitHub no-reply address. I also removed macOS metadata. These changes gave the restored commit a new hash.

[GNU General Public License v3](LICENSE.txt)
