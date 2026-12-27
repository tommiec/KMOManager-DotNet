# KMOManager · C# and WPF

**2022 · VDAB · .NET** → [2026 · HOGENT · Java](https://github.com/tommiec/KMOManager-Java) (private during assessment)

I built this Windows app during my .NET training at VDAB. It manages stock, records customer orders and generates PDF invoices.

## What changed in Java

In 2022, the [order screen](KMOManager/OrderManagement.xaml.cs#L109-L116) updated stock directly, even when an item was sold out.

Four years later, I revisited inventory management at HOGENT. The Java product now rejects changes that would make stock negative. JUnit tests verify that rejected changes leave stock untouched.

## Run locally

Requires Windows, Visual Studio with the .NET desktop workload, the .NET 6 SDK and SQL Server.

Use fictional data and a disposable password. The login code compares passwords in plain text.

1. Set `KMOMANAGER_CONNECTION_STRING` before opening Visual Studio. For LocalDB, use `Server=(localdb)\MSSQLLocalDB;Database=KMOManager;Integrated Security=True;`.
2. Open [KMOManager.sln](KMOManager.sln), restore NuGet packages and select KMOManager as the startup project.
3. Run `Update-Database` in the Package Manager Console.
4. Add a test employee to `Employees`. Supply a first name, last name, email and password. Set `Role = 0`, `IsActive = 1` and `LastSeen` to the current time.
5. Start the app and sign in with that account.

## Archive

I restored the original commit from 9 June 2022. I moved the connection string to an environment variable, updated my email and removed macOS metadata. This changed the commit hash.

[GNU General Public License v3](LICENSE.txt)
