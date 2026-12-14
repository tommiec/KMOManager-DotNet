# KMOManager · C# and WPF

I built this desktop application during my VDAB .NET developer training in 2022. It helps a small business manage inventory, record customer orders and generate invoices. *KMO* is the Dutch abbreviation for a small or medium-sized business.

Four years later, I revisited the inventory workflow in my second year of Applied Computer Science at HOGENT. I chose clothing and accessories for the [Java project](https://github.com/tommiec/KMOManager-Java), which is private during assessment.

## Follow a sale through the code

1. A warehouse employee enters a product's brand, size, colour, category, price and stock in [Product Management](KMOManager/ProductManagement.xaml.cs).
2. Sales staff select a customer and products. [Order Management](KMOManager/OrderManagement.xaml.cs) records order details, updates stock and calculates the invoice with 21% VAT. It can also export the invoice to PDF.
3. [Data Overview](KMOManager/DataOverview.xaml.cs) groups sales by product to show which items sold most and least often.

The [product model](KMOManager/Product.cs) stores the stock count. The order screen handles changes to it. In the Java version I moved the stock rules into the product itself so I could test cases such as selling the last shirt without opening a window or connecting to SQL Server.

## Run the historical version

Use Windows, Visual Studio with the .NET desktop development workload, the .NET 6 SDK and a local SQL Server instance. The solution uses WPF, Entity Framework Core 6 and Syncfusion PDF.

1. Set the **KMOMANAGER_CONNECTION_STRING** environment variable before launching Visual Studio. For SQL Server Express LocalDB with Windows authentication, a sample value is `Server=(localdb)\MSSQLLocalDB;Database=KMOManager;Integrated Security=True;`.
2. Open [KMOManager.sln](KMOManager.sln), restore NuGet packages and select KMOManager as the startup project.
3. Run `Update-Database` in the Package Manager Console to apply the [initial migration](KMOManager/Migrations/20220608095217_initial.cs).
4. The login screen expects an existing employee. Add a test row to `Employees` with a first name, last name, email, disposable password, `Role = 0` (admin), a current `LastSeen` timestamp and `IsActive = 1`. Start the application and sign in with those test details.

Use a local demonstration database with fictional data. The 2022 login code compares passwords as plain text.

## Archive notes

The original Git bundle contained one commit dated 9 June 2022. The public history keeps its date, author name and message. I replaced the embedded database connection string with an environment variable, used my GitHub no-reply address and removed macOS metadata. These changes give the restored commit a new hash.

[GNU General Public License v3](LICENSE.txt)
