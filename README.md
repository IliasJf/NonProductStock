# NonProductStock

A Windows desktop app for tracking **non-product stock** at a manufacturing site: the spare parts, tools and supplies a plant uses but doesn't sell. It records every movement in and out, shows what's in stock, and flags items that fall below their emergency level.

Built in 2022. **Stack:** C# WinForms (.NET Framework 4.7.2), SQL Server LocalDB, LINQ to SQL.

## Screens

- **Login:** username and password checked against the `Users` table. A **Change password** link sits under the sign-in button.
- **Components:** the catalogue: code, description, supplier, measure unit, unit price, emergency stock level and PO status. Add, edit, delete and search.
- **Operations:** each movement in or out, with quantity, type, site, recipient and time.
- **Stock:** total in, total out and current quantity per component.
- **Shortage:** components at or under their emergency stock, so they can be reordered in time.

## Run it

1. Open `NonProductStock.sln` in Visual Studio 2019 or newer, with the ".NET desktop development" workload.
2. Run `NP_Manager.sql` against `(LocalDB)\MSSQLLocalDB` to create the `NonProductManager` database:
   ```
   sqlcmd -S "(localdb)\MSSQL## Security

- Passwords are stored as salted PBKDF2-SHA256 hashes (`Security.cs`), never as text.
- An account added by hand in SQL with a plain-text password, or saved by the 2022 version, still signs in once; its password is replaced by a hash at that sign-in.
- Sign-in goes through LINQ to SQL, which sends every value as a parameter, so typed text is never run as SQL.
- New passwords need at least 8 characters.

## Tests

`tests/SmokeTest.ps1` loads the built `NonProductStock.exe` and checks password hashing. With SQL Server LocalDB installed it also creates a test database and checks sign-in, the upgrade of a plain-text password, password changes and SQL injection attempts. GitHub Actions builds the app and runs it on Windows for every change.

## Known limits

This was an early project. Every account can edit stock; there are no roles yet.
