# KMOManager · C# and WPF

**2022 · VDAB · .NET** → [2026 · HOGENT · Java](https://github.com/tommiec/KMOManager-Java)

During my VDAB .NET developer training, I built a Windows application that takes a small business from entering stock to issuing a PDF invoice. *KMO* is the Dutch abbreviation for a small or medium-sized business.

Four years later, in my second year of Applied Computer Science at HOGENT, I revisited one part of that workflow in Java. I chose inventory because a single question reveals a lot about the design of both applications. **What stops a shop from selling an item that is already out of stock?**

## How my approach changed

The [Java repository](https://github.com/tommiec/KMOManager-Java) is private during assessment. Here are the key decisions you can trace back to this version.

1. **Protect stock wherever it changes.** In [UpdateStock](KMOManager/OrderManagement.xaml.cs#L109-L116), the order screen subtracts one even when stock is zero. In Java, every stock adjustment goes through the product. It accepts a reduction from five to zero and rejects a reduction from five to minus one.
2. **Test what happens after a failure.** This version has no automated test suite. In Java, a JUnit test checks that an invalid adjustment throws an exception and that all five items are still available. That second check catches a bug where the application reports an error after changing the quantity.
3. **Separate business logic from database access.** The WPF screens create their own [Entity Framework contexts](KMOManager/Context.cs). In Java, the inventory manager receives a data access interface through its constructor. I can run the same report against MySQL or against sample data supplied by Mockito.
4. **Define what a report counts.** [Data Overview](KMOManager/DataOverview.xaml.cs) uses LINQ to group sales by product. The Java report groups stock by category. Its tests check that two shirt sizes with 10 and 15 units produce one total of 25, and that an out-of-stock category still appears.
5. **Choose types that express business rules.** The original [Product](KMOManager/Product.cs) uses a single model and a `double` price. In Java, clothing requires a size, accessories require a type, and stock values use decimal arithmetic with `BigDecimal`.

## Follow a sale through the original application

1. A warehouse employee enters a product's brand, size, colour, category, price and stock in [Product Management](KMOManager/ProductManagement.xaml.cs).
2. Sales staff select a customer and products. [Order Management](KMOManager/OrderManagement.xaml.cs) records order details, updates stock and calculates the invoice with 21% VAT. It can also export the invoice to PDF.
3. [Data Overview](KMOManager/DataOverview.xaml.cs) groups sales by product to show which items sold most and least often.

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
