# KMOManager · C# and WPF

**2022 · VDAB · .NET** → [2026 · HOGENT · Java](https://github.com/tommiec/KMOManager-Java)

I built this Windows application during my VDAB .NET training in 2022. It helps a small business manage stock, process orders and issue PDF invoices. *KMO* is the Dutch abbreviation for a small or medium-sized business.

Four years later, I revisited inventory management at HOGENT. I narrowed the scope to clothing and accessories to focus on software design and testing. The [Java project](https://github.com/tommiec/KMOManager-Java) remains private during assessment.

## How my approach changed

1. **Separation of concerns.** The WPF screens handle input, business rules and database updates. In Java, I can change the console without rewriting stock calculations.
2. **Domain modelling.** One [product class](KMOManager/Product.cs) covers every item here. In Java, clothing and accessories share stock rules, but each requires its own details, such as a size or an accessory type.
3. **Business rules.** The [order screen](KMOManager/OrderManagement.xaml.cs#L109-L116) subtracts one even when an item is sold out. In Java, the product rejects any change that would make stock negative.
4. **Automated testing.** The original project has no automated tests. A Java test checks that requesting six shirts when only five are available leaves all five in stock.
5. **Database access.** Each WPF screen creates its own [database context](KMOManager/Context.cs). In Java, products and categories use the same operations to read and save data.
6. **Reporting.** Here, LINQ groups sales by product. In Java, Streams add up stock across sizes so the shop can see how many shirts remain.
7. **Monetary precision.** I used `double` for prices here. In Java, `BigDecimal` keeps calculations in decimal form, down to the cent.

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
