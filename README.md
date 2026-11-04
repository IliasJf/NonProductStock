# NonProductStock

A Windows desktop app for tracking **non-product stock** at a manufacturing site: the spare parts, tools and supplies a plant uses but doesn't sell. It records every movement in and out, shows what's in stock, and flags items that fall below their emergency level.

Built in 2022. **Stack:** C# WinForms (.NET Framework 4.7.2), SQL Server LocalDB, LINQ to SQL.

## Screens

- **Login:** username and password checked against the `Users` table.
- **Components:** the catalogue: code, description, supplier, measure unit, unit price, emergency stock level and PO status. Add, edit, delete and search.
- **Operations:** each movement in or out, with quantity, type, site, recipient and time.
- **Stock:** total in, total out and current quantity per component.
- **Shortage:** components at or under their emergency stock, so they can be reordered in time.

## Run it

1. Open `NonProductStock.sln` in Visual Studio 2019 or newer, with the ".NET desktop development" workload.
2. Run `NP_Manager.sql` against `(LocalDB)\MSSQLLocalDB` to create the `NonProductManager` database, then add a user to the `Users` table.
3. Press F5. The connection string is in `App.config`.

## Known limits

This was an early project and is kept as it was written. Passwords are stored and compared as plain text; a real deployment should store salted hashes (for example with `Rfc2898DeriveBytes`) and add roles for who may edit stock.
